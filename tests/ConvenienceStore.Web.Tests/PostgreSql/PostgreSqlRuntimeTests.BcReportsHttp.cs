using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// BC-01/BC-02: the report API is exercised through the real authenticated .NET HTTP
// application, against a disposable PostgreSQL 17 database on loopback only.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Bc02_HttpMonthlyRevenue_UsesVietnamMonthBoundariesAndExcludesCancelledInvoices()
    {
        var product = await Product();
        var paidAt = new[]
        {
            new DateTime(2026, 10, 31, 16, 59, 59, DateTimeKind.Utc), // Oct 31 23:59:59 +07
            new DateTime(2026, 10, 31, 17, 00, 00, DateTimeKind.Utc), // Nov 01 00:00:00 +07
            new DateTime(2026, 11, 30, 16, 59, 59, DateTimeKind.Utc), // Nov 30 23:59:59 +07
            new DateTime(2026, 11, 30, 17, 00, 00, DateTimeKind.Utc)  // Dec 01 00:00:00 +07
        };
        await using (var db = Db())
        {
            for (var i = 0; i < paidAt.Length; i++)
            {
                var cartId = await db.InsertIdAsync(
                    "INSERT INTO gio_hang(thu_ngan_id,trang_thai) VALUES(2,'DA_HOAN_TAT')",
                    default);
                var status = i == 2 ? "DA_HUY" : "DA_THANH_TOAN";
                var invoiceId = await db.InsertIdAsync(
                    """
                    INSERT INTO hoa_don(ma_hoa_don,gio_hang_id,thu_ngan_id,thanh_toan_luc,
                       trang_thai,tong_tien_hang,tong_giam,tong_thanh_toan,tien_khach_dua,tien_thua,
                       nguoi_huy_id,huy_luc,ly_do_huy)
                    VALUES(@code,@cart,2,@paid,@status,20000,0,20000,20000,0,
                       CASE WHEN @status='DA_HUY' THEN 1 ELSE NULL END,
                       CASE WHEN @status='DA_HUY' THEN @paid ELSE NULL END,
                       CASE WHEN @status='DA_HUY' THEN 'Huy kiem thu BC02' ELSE NULL END)
                    """, default, ("@code", "HD-BC-MONTH-" + i), ("@cart", cartId),
                    ("@paid", paidAt[i]), ("@status", status));
                await db.ChayAsync(
                    """
                    INSERT INTO ct_hoa_don(hoa_don_id,san_pham_id,ten_san_pham,don_vi_tinh,
                       so_luong,don_gia,giam_don_vi,gia_von)
                    VALUES(@invoice,@product,'Sữa tươi','Hộp',1,20000,0,5000)
                    """, default, ("@invoice", invoiceId), ("@product", product));
            }
        }

        var address = await StartWeb();
        using var admin = await Nh03Client(address, "pg_admin");
        using var november = await admin.GetAsync(
            "/api/reports/revenue?period=custom&from=2026-11-01&to=2026-11-30");
        Assert.Equal(HttpStatusCode.OK, november.StatusCode);
        using var json = JsonDocument.Parse(await november.Content.ReadAsStringAsync());
        Assert.Equal("BC-02", json.RootElement.GetProperty("code").GetString());
        Assert.Equal("2026-11-01", json.RootElement.GetProperty("range").GetProperty("from").GetString());
        Assert.Equal("2026-11-30", json.RootElement.GetProperty("range").GetProperty("to").GetString());
        var metrics = json.RootElement.GetProperty("metrics").EnumerateArray().ToArray();
        Assert.Equal(1, metrics[0].GetProperty("value").GetInt64()); // Only Nov 01 paid, not cancelled
        Assert.Equal(20000, metrics[3].GetProperty("value").GetInt64());
    }

    [Fact]
    public async Task Bc01_Bc02_HttpReports_EnforceAdminAndRejectInvalidMonthlyRange()
    {
        var address = await StartWeb();
        using (var anonymous = new HttpClient { BaseAddress = address })
        {
            foreach (var path in new[] { "/api/reports/dashboard", "/api/reports/revenue" })
            {
                using var denied = await anonymous.GetAsync(path);
                Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
            }
        }

        using var cashier = await Nh03Client(address, "pg_cashier");
        foreach (var path in new[] { "/api/reports/dashboard", "/api/reports/revenue" })
        {
            using var denied = await cashier.GetAsync(path);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        }

        using var admin = await Nh03Client(address, "pg_admin");
        using (var dashboard = await admin.GetAsync("/api/reports/dashboard"))
        {
            Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
            using var json = JsonDocument.Parse(await dashboard.Content.ReadAsStringAsync());
            Assert.Equal(7, json.RootElement.GetProperty("last7Days").GetArrayLength());
            Assert.Equal(0, json.RootElement.GetProperty("today").GetProperty("invoiceCount").GetInt32());
        }
        foreach (var path in new[]
        {
            "/api/reports/revenue?period=custom&from=2026-12-01&to=2026-11-01",
            "/api/reports/revenue?period=custom&from=2025-01-01&to=2026-11-01"
        })
        {
            using var invalid = await admin.GetAsync(path);
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        }

        await using var verify = Db();
        Assert.Empty(await verify.HoaDons.AsNoTracking().ToListAsync());
    }
}
