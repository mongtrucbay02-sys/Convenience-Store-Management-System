using System.Net;
using System.Text.Json;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// AUTH-05: HTTP authorization and pagination are separate from existing service-level tests.
// The inherited fixture refuses non-loopback connections and owns its disposable PG17 database.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Auth05_HttpAdminCanPageFilterAndSortWithoutExposingPasswordFields()
    {
        await using (var db = Db())
            await db.ChayAsync(
                """
                INSERT INTO tai_khoan(ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                SELECT 'qa_auth05_' || n, 'unused-test-hash', 'Nhân viên QA ' || n, 2, FALSE
                FROM generate_series(1,5) AS n
                """, default);

        var address = await StartWeb();
        using var admin = await Nh03Client(address, "pg_admin");

        using var first = JsonDocument.Parse(await admin.GetStringAsync(
            "/api/v1/accounts?page=1&size=2&sort=tenDangNhap"));
        using var second = JsonDocument.Parse(await admin.GetStringAsync(
            "/api/v1/accounts?page=2&size=2&sort=tenDangNhap"));

        Assert.Equal(7, first.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(1, first.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(2, first.RootElement.GetProperty("size").GetInt32());
        Assert.Equal(2, first.RootElement.GetProperty("items").GetArrayLength());
        Assert.Equal(2, second.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(2, second.RootElement.GetProperty("items").GetArrayLength());

        var firstNames = first.RootElement.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("tenDangNhap").GetString()!).ToArray();
        var secondNames = second.RootElement.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("tenDangNhap").GetString()!).ToArray();
        Assert.Equal(new[] { "pg_admin", "pg_cashier" }, firstNames);
        Assert.Equal(new[] { "qa_auth05_1", "qa_auth05_2" }, secondNames);

        // Passwords and hashes are never part of AUTH-05 responses.
        foreach (var doc in new[] { first, second })
        {
            foreach (var item in doc.RootElement.GetProperty("items").EnumerateArray())
            {
                Assert.False(item.TryGetProperty("matKhauBam", out _));
                Assert.False(item.TryGetProperty("matKhauTam", out _));
                Assert.False(item.TryGetProperty("matKhau", out _));
            }
        }

        using var filtered = JsonDocument.Parse(await admin.GetStringAsync(
            "/api/v1/accounts?keyword=qa_auth05&vaiTro=TN&trangThai=HOAT_DONG&sort=tenDangNhap&page=2&size=2"));
        Assert.Equal(5, filtered.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(2, filtered.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(new[] { "qa_auth05_3", "qa_auth05_4" },
            filtered.RootElement.GetProperty("items").EnumerateArray()
                .Select(item => item.GetProperty("tenDangNhap").GetString()).ToArray());
        Assert.All(filtered.RootElement.GetProperty("items").EnumerateArray(),
            item => Assert.Equal("TN", item.GetProperty("vaiTro").GetProperty("ma").GetString()));
    }

    [Fact]
    public async Task Auth05_HttpAnonymousAndStaffCannotReadAccountList()
    {
        await using (var db = Db())
            await db.ChayAsync(
                """
                INSERT INTO tai_khoan(ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                VALUES ('pg_warehouse',@hash,'Kho AUTH-05',3,FALSE)
                """, default,
                ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), Password)));

        var address = await StartWeb();
        using (var anonymous = new HttpClient { BaseAddress = address })
        using (var blocked = await anonymous.GetAsync("/api/v1/accounts"))
            Assert.Equal(HttpStatusCode.Unauthorized, blocked.StatusCode);

        foreach (var login in new[] { "pg_cashier", "pg_warehouse" })
        {
            using var client = await Nh03Client(address, login);
            using var blocked = await client.GetAsync("/api/v1/accounts?page=1&size=2");
            Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        }

        await using var verify = Db();
        Assert.Equal(3, await verify.TaiKhoans.AsNoTracking().CountAsync());
    }

    [Fact]
    public async Task Auth05_HttpRejectsInvalidFiltersAndParameterizesUntrustedKeyword()
    {
        var address = await StartWeb();
        using var admin = await Nh03Client(address, "pg_admin");
        foreach (var query in new[]
        {
            "page=0", "size=0", "vaiTro=ROOT", "trangThai=UNKNOWN",
            "sort=matKhauBam", "sort=tenDangNhap;DROP%20TABLE%20tai_khoan"
        })
        {
            using var response = await admin.GetAsync("/api/v1/accounts?" + query);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        using (var malformed = await admin.GetAsync("/api/v1/accounts?page=not-a-number"))
            Assert.Equal(HttpStatusCode.BadRequest, malformed.StatusCode);

        var hostile = Uri.EscapeDataString("' OR 1=1 --");
        using (var response = await admin.GetAsync("/api/v1/accounts?keyword=" + hostile))
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(0, document.RootElement.GetProperty("total").GetInt32());
            Assert.Empty(document.RootElement.GetProperty("items").EnumerateArray());
        }

        // The failed/hostile requests never change account records.
        await using var verify = Db();
        Assert.Equal(2, await verify.TaiKhoans.AsNoTracking().CountAsync());
    }
}
