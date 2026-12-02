using System.Net;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// WR-10/POS-08: real HTTP session, CSRF and disposable PostgreSQL 17.
// Explicitly tests stock neutrality and non-ownership, not staging release acceptance.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Wr10_HttpHoldRecall_RejectsMissingCsrfAndPreservesStock()
    {
        var product = await Product(stock: 9);
        var address = await StartWeb();
        using var cashier = await Nh03Client(address, "pg_cashier");
        var token = await Nh03Token(cashier, "/Pos");

        using (var noToken = await cashier.PostAsync("/Pos/Hold",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["note"] = "missing csrf"
            })))
            Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);

        using (var add = await cashier.PostAsync("/Pos/Add",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["productId"] = product.ToString()
            })))
            Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);

        long heldId;
        using (var hold = await cashier.PostAsync("/Pos/Hold",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["note"] = "Khách quay lại"
            })))
            Assert.Equal(HttpStatusCode.Redirect, hold.StatusCode);

        await using (var db = Db())
        {
            var held = await db.GioHangs.AsNoTracking().SingleAsync(x => x.TrangThai == "TAM_GIU");
            heldId = held.Id;
            Assert.Equal(2L, held.ThuNganId);
            Assert.Equal("Khách quay lại", held.GhiChuTamGiu);
            Assert.Equal(9, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Empty(await db.TheKhos.AsNoTracking().ToListAsync());
            Assert.Empty(await db.HoaDons.AsNoTracking().ToListAsync());
        }

        using (var invalid = await cashier.PostAsync("/Pos/Recall",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["orderId"] = "0"
            })))
            Assert.Equal(HttpStatusCode.Redirect, invalid.StatusCode);

        await using (var db = Db())
            Assert.Equal("TAM_GIU", (await db.GioHangs.AsNoTracking().SingleAsync(g => g.Id == heldId)).TrangThai);

        using (var recall = await cashier.PostAsync("/Pos/Recall",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["orderId"] = heldId.ToString()
            })))
            Assert.Equal(HttpStatusCode.Redirect, recall.StatusCode);

        await using (var db = Db())
        {
            Assert.Equal("DANG_BAN", (await db.GioHangs.AsNoTracking().SingleAsync(g => g.Id == heldId)).TrangThai);
            Assert.Equal(9, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Empty(await db.TheKhos.AsNoTracking().ToListAsync());
            Assert.Empty(await db.HoaDons.AsNoTracking().ToListAsync());
        }

        // An already recalled cart cannot be recalled a second time.
        using (var repeat = await cashier.PostAsync("/Pos/Recall",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["orderId"] = heldId.ToString()
            })))
            Assert.Equal(HttpStatusCode.Redirect, repeat.StatusCode);

        await using var final = Db();
        Assert.Equal(1, await final.GioHangs.CountAsync(g => g.TrangThai == "DANG_BAN" && g.ThuNganId == 2));
        Assert.Equal(0, await final.GioHangs.CountAsync(g => g.TrangThai == "TAM_GIU" && g.ThuNganId == 2));
        Assert.Equal(9, (await final.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
    }
}
