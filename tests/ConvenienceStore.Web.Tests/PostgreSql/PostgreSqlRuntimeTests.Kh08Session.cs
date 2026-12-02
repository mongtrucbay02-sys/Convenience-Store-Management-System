using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Customers.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

public sealed partial class PostgreSqlRuntimeTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Kh08_ValidAntiforgeryCannotBypassFreezeOrExpiredProductionSession(bool expireSession)
    {
        long customerId;
        await using (var setup = Db())
            customerId = await new CustomerService(setup).SaveAsync(null,
                new() { Name = "Khách kiểm tra phiên", Phone = "0901444555" }, 1, default);
        var address = await StartWeb();
        var cookies = new CookieContainer();
        using var client = new HttpClient(new HttpClientHandler { CookieContainer = cookies, AllowAutoRedirect = false })
            { BaseAddress = address };
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new { tenDangNhap = "pg_admin", matKhau = Password });
        Assert.True(login.IsSuccessStatusCode, await login.Content.ReadAsStringAsync());
        var form = await client.GetStringAsync("/Customers/Create");
        var tokenInput = Assert.Single(Regex.Matches(form, "<input\\b[^>]*>", RegexOptions.IgnoreCase)
            .Cast<Match>(), match => match.Value.Contains("name=\"__RequestVerificationToken\"", StringComparison.Ordinal));
        var token = WebUtility.HtmlDecode(Regex.Match(tokenInput.Value, "\\bvalue=\"([^\"]+)\"").Groups[1].Value);
        Assert.False(string.IsNullOrWhiteSpace(token));
        var session = cookies.GetCookies(address)["cs_session"]!.Value;

        // Positive control: MVC antiforgery accepts this cookie/token pair. Invalid model avoids customer writes.
        using var control = await client.PostAsync("/Customers/Save", new FormUrlEncodedContent(new Dictionary<string,string>
        {
            ["__RequestVerificationToken"] = token, ["Name"] = "", ["Phone"] = ""
        }));
        Assert.Equal(HttpStatusCode.OK, control.StatusCode);

        if (expireSession)
        {
            await using var expire = Db();
            var count = await expire.ChayAsync("""
                UPDATE phien_dang_nhap SET ngay_tao=NOW()-INTERVAL '1 hour',het_han_luc=NOW()-INTERVAL '1 second'
                WHERE token_bam=@token
                """, default, ("@token", TokenPhien.Bam(session)));
            Assert.Equal(1, count);
        }
        using var response = await client.PostAsync($"/Customers/Adjust/{customerId}",
            new FormUrlEncodedContent(new Dictionary<string,string>
            {
                ["__RequestVerificationToken"] = token, ["Points"] = "100", ["Reason"] = "Không được ghi điểm"
            }));
        Assert.Equal(expireSession ? HttpStatusCode.Unauthorized : HttpStatusCode.Forbidden, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        if (expireSession)
        {
            Assert.Equal("HET_PHIEN", error.GetProperty("code").GetString());
            Assert.Null(cookies.GetCookies(address)["cs_session"]);
        }
        else
        {
            Assert.Equal(403, error.GetProperty("status").GetInt32());
            Assert.Equal("CHUC_NANG_DANG_KHOA", error.GetProperty("code").GetString());
            Assert.Equal("KH-08", error.GetProperty("feature").GetString());
        }
        await using var verify = Db();
        Assert.Equal(0, (await verify.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == customerId)).DiemHienCo);
        Assert.False(await verify.LichSuDiems.AnyAsync(l => l.KhachHangId == customerId));
    }
}
