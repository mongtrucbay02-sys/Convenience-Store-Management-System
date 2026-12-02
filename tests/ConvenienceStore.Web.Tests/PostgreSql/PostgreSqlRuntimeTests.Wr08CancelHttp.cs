using System.Net;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// WR-08/POS-12: exercise actual MVC cancellation, session and antiforgery
// against a disposable loopback PostgreSQL 17 database, not shared Supabase.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Wr08_HttpCancelPaidInvoice_AdminOnlyCsrfAndExactlyOnceCashStockPoints()
    {
        var invoiceId = await Sale(quantity: 2, customer: true);
        await using (var db = Db())
        {
            Assert.Equal("DA_THANH_TOAN",
                (await db.HoaDons.AsNoTracking().SingleAsync()).TrangThai);
            Assert.Equal(18, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Equal(4, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
            Assert.Equal(1040000L, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
            Assert.Single(await db.GiaoDichTienMats.AsNoTracking().ToListAsync());
        }

        var address = await StartWeb();
        using var cashier = await Nh03Client(address, "pg_cashier");
        var cashierToken = await Nh03Token(cashier, "/Pos");
        using (var denied = await cashier.PostAsync($"/Invoices/{invoiceId}/cancel",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = cashierToken,
                ["reason"] = "Thu ngân không có quyền hủy"
            })))
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var admin = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(admin, $"/Invoices/{invoiceId}");

        using (var noToken = await admin.PostAsync($"/Invoices/{invoiceId}/cancel",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["reason"] = "Thiếu CSRF"
            })))
            Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);

        using (var noReason = await admin.PostAsync($"/Invoices/{invoiceId}/cancel",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["reason"] = " "
            })))
            Assert.Equal(HttpStatusCode.Redirect, noReason.StatusCode);

        await using (var db = Db())
        {
            Assert.Equal("DA_THANH_TOAN",
                (await db.HoaDons.AsNoTracking().SingleAsync()).TrangThai);
            Assert.Equal(18, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Equal(1040000L, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
            Assert.Empty(await db.HoanTienHoaDons.AsNoTracking().ToListAsync());
        }

        Task<HttpResponseMessage> Cancel() =>
            admin.PostAsync($"/Invoices/{invoiceId}/cancel",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = token,
                    ["reason"] = "Khách hoàn toàn bộ hóa đơn WR08"
                }));

        using (var cancelled = await Cancel())
            Assert.Equal(HttpStatusCode.Redirect, cancelled.StatusCode);

        await using (var db = Db())
        {
            var invoice = await db.HoaDons.AsNoTracking().SingleAsync();
            Assert.Equal("DA_HUY", invoice.TrangThai);
            Assert.Equal(20, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Equal(0, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
            Assert.Equal(1000000L, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
            Assert.Equal(1, await db.GiaoDichTienMats.CountAsync(x => x.Loai == "CHI_HUY_HOA_DON"));
            Assert.Single(await db.HoanTienHoaDons.AsNoTracking().ToListAsync());
            Assert.Equal(1, await db.TheKhos.CountAsync(x => x.LoaiBienDong == "HUY_HOA_DON"));
        }

        using (var repeated = await Cancel())
            Assert.Equal(HttpStatusCode.Redirect, repeated.StatusCode);

        await using var final = Db();
        Assert.Equal("DA_HUY", (await final.HoaDons.AsNoTracking().SingleAsync()).TrangThai);
        Assert.Equal(20, (await final.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(0, (await final.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        Assert.Equal(1000000L, (await final.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
        Assert.Equal(1, await final.GiaoDichTienMats.CountAsync(x => x.Loai == "CHI_HUY_HOA_DON"));
        Assert.Single(await final.HoanTienHoaDons.AsNoTracking().ToListAsync());
        Assert.Equal(1, await final.TheKhos.CountAsync(x => x.LoaiBienDong == "HUY_HOA_DON"));
    }
}
