using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// Official Must NH-06: POST confirmation using a real login, cookies and CSRF.
// The shared fixture creates and drops a unique PostgreSQL 17 database on loopback.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Nh06_HttpConfirmOnce_MovesStockAndRejectsDuplicateWithoutExtraLedger()
    {
        var product = await Product(stock: 8);
        long supplierId;
        await using (var db = Db())
            supplierId = await db.InsertIdAsync(
                "INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES ('NCC-NH06','NCC NH06 HTTP','0909876544')",
                default);

        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var createToken = await Nh03Token(client, "/NhapHang/Tao");
        using (var create = await client.PostAsync("/NhapHang/Tao",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = createToken,
                ["SupplierId"] = supplierId.ToString(),
                ["SupplierDocument"] = "NH06-HTTP",
                ["Lines[0].ProductId"] = product.ToString(),
                ["Lines[0].Quantity"] = "4",
                ["Lines[0].UnitCost"] = "9000"
            })))
            Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);

        long receiptId;
        await using (var db = Db())
        {
            var draft = await db.PhieuNhaps.AsNoTracking().Include(r => r.CtPhieuNhaps).SingleAsync();
            receiptId = draft.Id;
            Assert.Equal("NHAP", draft.TrangThai);
            Assert.Equal(36000L, draft.TongTien);
            Assert.Equal(8, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Empty(await db.TheKhos.AsNoTracking().ToListAsync());
        }

        // Same authenticated session / genuine form token; no direct service call.
        var confirmToken = await Nh03Token(client, "/NhapHang/" + receiptId);
        async Task<HttpResponseMessage> Confirm() =>
            await client.PostAsync($"/NhapHang/{receiptId}/XacNhan",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = confirmToken
                }));

        using (var confirm = await Confirm())
            Assert.Equal(HttpStatusCode.Redirect, confirm.StatusCode);
        await using (var db = Db())
        {
            var saved = await db.PhieuNhaps.AsNoTracking().SingleAsync();
            Assert.Equal("DA_NHAP_KHO", saved.TrangThai);
            Assert.Equal(12, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Single(await db.TheKhos.AsNoTracking().ToListAsync());
        }

        // A repeated POST may redirect with a user-facing error, but must never double-stock.
        using (var again = await Confirm())
            Assert.Equal(HttpStatusCode.Redirect, again.StatusCode);
        await using (var db = Db())
        {
            Assert.Equal("DA_NHAP_KHO", (await db.PhieuNhaps.AsNoTracking().SingleAsync()).TrangThai);
            Assert.Equal(12, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
            Assert.Single(await db.TheKhos.AsNoTracking().ToListAsync());
        }
    }

    [Fact]
    public async Task Nh06_HttpRejectsMissingCsrfAndCashier_EvenWithValidToken()
    {
        var product = await Product(stock: 6);
        await using (var db = Db())
        {
            var supplier = await db.InsertIdAsync(
                "INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES ('NCC-NH06-2','NCC confirm guard','0909876545')",
                default);
            await db.ChayAsync(
                "INSERT INTO phieu_nhap(ma_phieu,nha_cung_cap_id,ngay_nhap,trang_thai,tong_tien,nguoi_lap_id) VALUES ('PN-NH06-GUARD',@supplier,CURRENT_DATE,'NHAP',18000,1)",
                default, ("@supplier", supplier));
            var receipt = await db.PhieuNhaps.AsNoTracking().SingleAsync();
            await db.ChayAsync(
                "INSERT INTO ct_phieu_nhap(phieu_nhap_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,gia_nhap) VALUES (@receipt,@product,'Sữa tươi','Hộp',2,9000)",
                default, ("@receipt", receipt.Id), ("@product", product));
        }

        var address = await StartWeb();
        using var admin = await Nh03Client(address, "pg_admin");
        var receiptId = (await ReadDraftId()).ToString();
        using (var noToken = await admin.PostAsync($"/NhapHang/{receiptId}/XacNhan",
            new FormUrlEncodedContent(new Dictionary<string, string>())))
            Assert.Equal(HttpStatusCode.BadRequest, noToken.StatusCode);

        using var cashier = await Nh03Client(address, "pg_cashier");
        var token = await Nh03Token(cashier, "/Pos");
        using (var denied = await cashier.PostAsync($"/NhapHang/{receiptId}/XacNhan",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            })))
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        await using var verify = Db();
        Assert.Equal("NHAP", (await verify.PhieuNhaps.AsNoTracking().SingleAsync()).TrangThai);
        Assert.Equal(6, (await verify.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Empty(await verify.TheKhos.AsNoTracking().ToListAsync());

        async Task<long> ReadDraftId()
        {
            await using var db = Db();
            return (await db.PhieuNhaps.AsNoTracking().SingleAsync()).Id;
        }
    }
}
