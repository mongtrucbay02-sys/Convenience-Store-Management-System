using System.Net;
using System.Text.Json;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Shared.Data;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// BM-07: an unauthorized JSON consumer must not receive the property name "giaVon" at all.
// Verify the real HTTP serializer for SP-01 and SP-02 using three authenticated roles on isolated PG17.
public sealed partial class PostgreSqlRuntimeTests
{
    [Theory]
    [InlineData("pg_admin", true)]
    [InlineData("pg_warehouse", false)]
    [InlineData("pg_cashier", false)]
    public async Task Bm07_HttpProductListAndDetails_OmitCostForNonAdmin(string login, bool canSeeCost)
    {
        var id = await Product(stock: 7);
        await using (var db = Db())
            await db.ChayAsync(
                """
                INSERT INTO tai_khoan(ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                VALUES ('pg_warehouse',@hash,'Kho SP-01 BM07',3,FALSE)
                """,
                default,
                ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), Password)));

        var address = await StartWeb();
        using var client = await Nh03Client(address, login);

        using var list = await client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        using (var json = JsonDocument.Parse(await list.Content.ReadAsStringAsync()))
        {
            var product = json.RootElement.GetProperty("items").EnumerateArray().Single();
            Assert.Equal(id, product.GetProperty("id").GetInt64());
            Assert.Equal(7, product.GetProperty("tonKho").GetInt32());
            Assert.Equal(canSeeCost, product.TryGetProperty("giaVon", out var cost));
            if (canSeeCost) Assert.Equal(5000M, cost.GetDecimal());
        }

        using var details = await client.GetAsync($"/api/v1/products/{id}");
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        using (var json = JsonDocument.Parse(await details.Content.ReadAsStringAsync()))
        {
            var product = json.RootElement;
            Assert.Equal(id, product.GetProperty("id").GetInt64());
            Assert.Equal(7, product.GetProperty("tonKho").GetInt32());
            Assert.Equal(canSeeCost, product.TryGetProperty("giaVon", out var cost));
            if (canSeeCost) Assert.Equal(5000M, cost.GetDecimal());
        }
    }
}
