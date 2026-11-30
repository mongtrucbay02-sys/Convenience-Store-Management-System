using System.Net;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// POS-05/POS-07: negative checkout paths must never commit cash, points or stock.
// Authenticated MVC HTTP + antiforgery with the disposable loopback PG17 fixture.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Pos05_Pos07_HttpInvalidAndInsufficientCash_DoNotCreateInvoiceOrMoveStock()
    {
        var productId = await Product(stock: 3);
        var address = await StartWeb();
        using var cashier = await Nh03Client(address, "pg_cashier");
        var token = await Nh03Token(cashier, "/Pos");

        using (var add = await cashier.PostAsync("/Pos/Add",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["productId"] = productId.ToString()
            })))
            Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);

        using (var cash = await cashier.GetAsync("/Pos/Cash"))
            Assert.Equal(HttpStatusCode.OK, cash.StatusCode);

        // The confirmation screen may show an error but cannot record a payment.
        foreach (var invalid in new[] { "-1", "abc", "0", "19999" })
        {
            using var response = await cashier.PostAsync("/Pos/ConfirmCash",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = token,
                    ["cashReceived"] = invalid
                }));
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var html = await response.Content.ReadAsStringAsync();
            Assert.Contains(invalid is "-1" or "abc" ? "Tiền khách đưa không hợp lệ" : "Khách đưa chưa đủ",
                html, StringComparison.OrdinalIgnoreCase);
        }

        // CompleteOrder revalidates cash on the server; bypassing the UI is not enough.
        foreach (var invalid in new[] { "-1", "abc", "0", "19999" })
        {
            using var response = await cashier.PostAsync("/Pos/CompleteOrder",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = token,
                    ["cashReceived"] = invalid
                }));
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.NotNull(response.Headers.Location);
            Assert.Contains("/Pos/Cash", response.Headers.Location!.OriginalString,
                StringComparison.OrdinalIgnoreCase);
        }

        using (var missingCsrf = await cashier.PostAsync("/Pos/CompleteOrder",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["cashReceived"] = "20000"
            })))
            Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);

        await using var db = Db();
        Assert.Empty(await db.HoaDons.AsNoTracking().ToListAsync());
        Assert.Empty(await db.TheKhos.AsNoTracking().ToListAsync());
        Assert.Empty(await db.GiaoDichTienMats.AsNoTracking().ToListAsync());
        Assert.Equal(3, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(1000000L, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
        Assert.Equal(1, await db.CtGioHangs.CountAsync());
    }

    [Fact]
    public async Task Pos01_HttpAnonymousAndAdminCannotStartCashierCart()
    {
        await Product(stock: 3);
        var address = await StartWeb();
        using (var anonymous = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false
        }) { BaseAddress = address })
        using (var response = await anonymous.GetAsync("/Pos"))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var admin = await Nh03Client(address, "pg_admin");
        using (var denied = await admin.GetAsync("/Pos"))
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        // A genuine admin token from a permitted page still cannot bypass role guards.
        var token = await Nh03Token(admin, "/CashLedger");
        using (var denied = await admin.PostAsync("/Pos/Add",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token, ["productId"] = "1"
            })))
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        await using var db = Db();
        Assert.Empty(await db.GioHangs.AsNoTracking().ToListAsync());
        Assert.Empty(await db.HoaDons.AsNoTracking().ToListAsync());
        Assert.Empty(await db.TheKhos.AsNoTracking().ToListAsync());
    }
}
