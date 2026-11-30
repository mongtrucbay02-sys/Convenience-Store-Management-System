using System.Net;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// KHO-01 role acceptance at MVC/HTTP layer with real session and isolated PG17.
// This does not replace the effective TO-BE database role/ACL release rehearsal.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Kho01_HttpStockView_AllGrantedRoles_ReadOnly()
    {
        await Product(stock: 3);
        await using (var db = Db())
        {
            await db.ChayAsync(
                """
                INSERT INTO tai_khoan(ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                VALUES ('pg_warehouse',@hash,'Nhân viên kho KHO-01',3,FALSE)
                """,
                default,
                ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), Password)));
        }

        var address = await StartWeb();
        foreach (var account in new[] { "pg_admin", "pg_warehouse", "pg_cashier" })
        {
            using var client = await Nh03Client(address, account);
            using var response = await client.GetAsync("/Kho");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
            Assert.Contains("Sữa tươi", page);
        }

        await using var verify = Db();
        Assert.Equal(3, (await verify.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Empty(await verify.TheKhos.AsNoTracking().ToListAsync());
        Assert.Empty(await verify.HoaDons.AsNoTracking().ToListAsync());
    }
}
