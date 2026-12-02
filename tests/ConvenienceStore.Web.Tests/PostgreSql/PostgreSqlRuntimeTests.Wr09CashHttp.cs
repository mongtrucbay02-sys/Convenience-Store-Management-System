using System.Net;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// WR-09: one-time opening cash balance using real MVC auth/session/CSRF and isolated PG17.
// This verifies application behavior, not a live cash count or the final TO-BE database role.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Wr09_HttpOpeningCash_AdminOnlyCsrfStaleVersionAndExactlyOnce()
    {
        // Runtime fixture normally starts with an already-confirmed cash balance.
        // Only reset the isolated test database created by PostgreSqlRuntimeTests.InitializeAsync.
        await using (var db = Db())
            await db.ChayAsync("UPDATE quy_tien_mat SET da_chot_so_du_dau=FALSE WHERE id=1", default);

        var address = await StartWeb();
        using var cashier = await Nh03Client(address, "pg_cashier");
        using (var deniedView = await cashier.GetAsync("/CashLedger"))
            Assert.Equal(HttpStatusCode.Forbidden, deniedView.StatusCode);
        var cashierToken = await Nh03Token(cashier, "/Pos");
        using (var deniedPost = await cashier.PostAsync("/CashLedger/ConfirmOpening",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = cashierToken,
                ["Counted"] = "1100000",
                ["ExpectedBalance"] = "1000000",
                ["Reason"] = "Thu ngân không được chốt"
            })))
            Assert.Equal(HttpStatusCode.Forbidden, deniedPost.StatusCode);

        using var admin = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(admin, "/CashLedger");
        Task<HttpResponseMessage> Post(long expected, long counted) =>
            admin.PostAsync("/CashLedger/ConfirmOpening", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = token,
                    ["ExpectedBalance"] = expected.ToString(),
                    ["Counted"] = counted.ToString(),
                    ["Reason"] = "Kiểm đếm đầu kỳ WR09"
                }));

        using (var missingCsrf = await admin.PostAsync("/CashLedger/ConfirmOpening",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["ExpectedBalance"] = "1000000",
                ["Counted"] = "1100000",
                ["Reason"] = "Thiếu CSRF"
            })))
            Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);

        // Invalid expected balance must not silently overwrite the ledger.
        using (var stale = await Post(900000, 1100000))
            Assert.Equal(HttpStatusCode.Redirect, stale.StatusCode);
        await using (var db = Db())
        {
            var cash = await db.QuyTienMats.AsNoTracking().SingleAsync();
            Assert.False(cash.DaChotSoDuDau);
            Assert.Equal(1000000L, cash.SoDu);
            Assert.Empty(await db.GiaoDichTienMats.AsNoTracking().ToListAsync());
        }

        using (var confirmed = await Post(1000000, 1100000))
            Assert.Equal(HttpStatusCode.Redirect, confirmed.StatusCode);
        await using (var db = Db())
        {
            var cash = await db.QuyTienMats.AsNoTracking().SingleAsync();
            Assert.True(cash.DaChotSoDuDau);
            Assert.Equal(1100000L, cash.SoDu);
            var entry = Assert.Single(await db.GiaoDichTienMats.AsNoTracking().ToListAsync());
            Assert.Equal("CHOT_SO_DU_DAU", entry.Loai);
            Assert.Equal(100000L, entry.SoTien);
            Assert.Equal(1000000L, entry.SoDuTruoc);
            Assert.Equal(1100000L, entry.SoDuSau);
            Assert.Equal(1L, entry.NguoiThucHienId);
        }

        // Repeated request cannot change cash or create a second ledger entry.
        using (var repeated = await Post(1100000, 1200000))
            Assert.Equal(HttpStatusCode.Redirect, repeated.StatusCode);
        await using var verify = Db();
        Assert.True((await verify.QuyTienMats.AsNoTracking().SingleAsync()).DaChotSoDuDau);
        Assert.Equal(1100000L, (await verify.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
        Assert.Single(await verify.GiaoDichTienMats.AsNoTracking().ToListAsync());
    }
}
