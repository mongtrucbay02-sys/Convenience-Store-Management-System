using ConvenienceStore.Web.Modules.Customers.Models;
using ConvenienceStore.Web.Modules.Customers.Services;
using ConvenienceStore.Web.Shared.Errors;
using ConvenienceStore.Web.Tests.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ConvenienceStore.Web.Tests;

[Collection(CsdlKhoCollection.Ten)]
public sealed class CustomerDatabaseTests(CsdlKhoFixture fixture)
{
    private static CustomerInput Input() => new() { Name = "Khách kiểm thử", Phone = "0" + Random.Shared.NextInt64(100000000,999999999) };

    [Fact]
    public async Task CreateSearchEdit_RejectsDuplicateAndPreservesPoints()
    {
        await using var db = fixture.TaoDbContext();
        var service = new CustomerService(db);
        var input = Input();
        var id = await service.SaveAsync(null, input, fixture.TaiKhoanAdminId, default);
        var row = Assert.Single(await service.SearchAsync(input.Phone, false, default));
        Assert.Equal(0u, row.Points);
        Assert.Equal(CustomerRules.MaskPhone(input.Phone), row.Phone);
        await Assert.ThrowsAsync<LoiNghiepVu>(() => service.SaveAsync(null, input, fixture.TaiKhoanAdminId, default));
        var edit = await service.GetInputAsync(id, default);
        edit.Name = "Tên đã sửa";
        await service.SaveAsync(id, edit, fixture.TaiKhoanAdminId, default);
        await Assert.ThrowsAsync<LoiNghiepVu>(() => service.SaveAsync(id, edit, fixture.TaiKhoanAdminId, default));
        Assert.Equal("Tên đã sửa", (await service.HistoryAsync(id, true, default)).Customer.Name);
    }

    [Fact]
    public async Task AdjustFrozen_PreservesHistoricalBalanceAndAnonymizesWithoutDeletingLedger()
    {
        await using var db = fixture.TaoDbContext();
        var service = new CustomerService(db);
        var id = await service.SaveAsync(null, Input(), fixture.TaiKhoanAdminId, default);
        // Historical snapshot predates the freeze; setup only, never an enabled adjustment route.
        await fixture.ChayAsync("""
            UPDATE khach_hang SET diem_hien_co=5 WHERE id=@id;
            INSERT INTO lich_su_diem(khach_hang_id,loai,so_diem,diem_sau,ly_do,nguoi_thuc_hien_id)
            VALUES(@id,'DIEU_CHINH',5,5,'Lịch sử trước khóa',@actor)
            """, ("@id", id), ("@actor", fixture.TaiKhoanAdminId));
        foreach (var points in new[] { 5, -6 })
        {
            var error = await Assert.ThrowsAsync<LoiNghiepVu>(() => service.AdjustAsync(id,
                new() { Points = points, Reason = "Không được thay đổi" }, fixture.TaiKhoanAdminId, default));
            Assert.Equal(403, error.MaHttp);
        }
        var history = await service.HistoryAsync(id, true, default);
        Assert.Equal(5u, history.Customer.Points);
        Assert.Single(history.Points);
        await service.DeleteAsync(id, default);
        var stored = await db.KhachHangs.AsNoTracking().SingleAsync(x => x.Id == id);
        Assert.Equal("DA_AN", stored.TrangThai);
        Assert.Null(stored.HoTen); Assert.Null(stored.SoDienThoai); Assert.Null(stored.Email);
        Assert.Single(await db.LichSuDiems.Where(x => x.KhachHangId == id).ToListAsync());
    }

    [Fact]
    public async Task AttachAndRemove_RepricesMemberPromotions_AndBlocksDeleteWhileAttached()
    {
        await using var db = fixture.TaoDbContext();
        var customers = new CustomerService(db);
        var customerId = await customers.SaveAsync(null, Input(), fixture.TaiKhoanAdminId, default);
        var login = "kh03" + Guid.NewGuid().ToString("N")[..10];
        await fixture.ChayAsync("""
            INSERT INTO tai_khoan (ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
            VALUES (@n,'test-only','Thu ngân test',(SELECT id FROM vai_tro WHERE ma='TN'),FALSE)
            """, ("@n", login));
        var cashier = Convert.ToInt32(await fixture.DocMotGiaTriAsync("SELECT id FROM tai_khoan WHERE ten_dang_nhap=@n", ("@n", login)));
        var http = new Microsoft.AspNetCore.Http.DefaultHttpContext {
            User = new System.Security.Claims.ClaimsPrincipal(new System.Security.Claims.ClaimsIdentity([
                new(System.Security.Claims.ClaimTypes.NameIdentifier, cashier.ToString()),
                new(System.Security.Claims.ClaimTypes.Role, "TN")], "Test")) };
        var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string,string?> { ["ConnectionStrings:CuaHang"] = fixture.ChuoiKetNoi }).Build();
        var cart = new ConvenienceStore.Web.Modules.Pos.Services.PosCartService(new Microsoft.AspNetCore.Http.HttpContextAccessor { HttpContext = http },
            new ConvenienceStore.Web.Modules.Pos.Services.PostgreSqlPosCatalog(config));
        await cart.GetCartAsync();
        int product = await new DuLieuTestKho(fixture).TaoSanPhamAsync("POS03");
        await fixture.ChayAsync("""
            INSERT INTO ct_gio_hang (gio_hang_id,san_pham_id,so_luong,don_gia)
            SELECT id,@p,1,25000 FROM gio_hang WHERE thu_ngan_id=@t AND trang_thai='DANG_BAN'
            """, ("@p", product), ("@t", cashier));
        var code = "KH" + Guid.NewGuid().ToString("N")[..12];
        await fixture.ChayAsync("""
            INSERT INTO chuong_trinh_khuyen_mai
            (ma,ten,loai_giam,gia_tri,bat_dau_luc,ket_thuc_luc,trang_thai,chi_thanh_vien,nguoi_tao_id)
            VALUES (@ma,'Thành viên','SO_TIEN',1000,NOW()-INTERVAL '1 day',NOW()+INTERVAL '1 day','DA_KICH_HOAT',TRUE,@a)
            """, ("@ma", code), ("@a", fixture.TaiKhoanAdminId));
        await fixture.ChayAsync("INSERT INTO khuyen_mai_san_pham SELECT id,@p FROM chuong_trinh_khuyen_mai WHERE ma=@ma", ("@p", product), ("@ma", code));
        Assert.Equal(0, (await cart.GetCartAsync()).Discount);
        Assert.Null(await cart.SetCustomerAsync(checked((int)customerId)));
        Assert.Equal(1000, (await cart.GetCartAsync()).Discount);
        await Assert.ThrowsAsync<LoiNghiepVu>(() => customers.DeleteAsync(customerId, default));
        Assert.Null(await cart.SetCustomerAsync(null));
        Assert.Equal(0, (await cart.GetCartAsync()).Discount);
        Assert.Null((await cart.GetCartAsync()).CustomerId);
    }

    [Theory]
    [InlineData(5)]
    [InlineData(-2)]
    [InlineData(0)]
    public async Task HelperCannotAdjustInsideTransactionAndCommitLeavesBalanceAndLedgerUnchanged(int delta)
    {
        await using var db = fixture.TaoDbContext();
        var id = await new CustomerService(db).SaveAsync(null, Input(), fixture.TaiKhoanAdminId, default);
        // An immutable historical event exists before the scope freeze.
        await fixture.ChayAsync("""
            UPDATE khach_hang SET diem_hien_co=5 WHERE id=@id;
            INSERT INTO lich_su_diem(khach_hang_id,loai,so_diem,diem_sau,ly_do,nguoi_thuc_hien_id)
            VALUES(@id,'DIEU_CHINH',5,5,'Lịch sử trước khóa',@actor)
            """, ("@id", id), ("@actor", fixture.TaiKhoanAdminId));
        var before = await db.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == id);
        var ledgerBefore = await db.LichSuDiems.AsNoTracking().Where(l => l.KhachHangId == id)
            .Select(l => new { l.Id, l.Loai, l.SoDiem, l.DiemSau, l.LyDo, l.NguoiThucHienId, l.ThoiDiem })
            .ToArrayAsync();
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            var error = await Assert.ThrowsAsync<LoiNghiepVu>(() => CustomerPoints.ChangeAsync(db,
                id, delta, "DIEU_CHINH", fixture.TaiKhoanAdminId, null, null, "Caller nội bộ", default));
            Assert.Equal(403, error.MaHttp);
            Assert.Equal("CHUC_NANG_DANG_KHOA", error.Ma);
            // A denial must not depend on the caller rolling its transaction back.
            await tx.CommitAsync();
        }
        var after = await db.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == id);
        Assert.Equal(before.DiemHienCo, after.DiemHienCo);
        Assert.Equal(before.PhienBan, after.PhienBan);
        Assert.Equal(ledgerBefore, await db.LichSuDiems.AsNoTracking().Where(l => l.KhachHangId == id)
            .Select(l => new { l.Id, l.Loai, l.SoDiem, l.DiemSau, l.LyDo, l.NguoiThucHienId, l.ThoiDiem })
            .ToArrayAsync());
    }

    [Fact]
    public async Task DeleteUnusedCustomer_RemovesRow()
    {
        await using var db = fixture.TaoDbContext();
        var service = new CustomerService(db);
        var id = await service.SaveAsync(null, Input(), fixture.TaiKhoanAdminId, default);
        await service.DeleteAsync(id, default);
        Assert.False(await db.KhachHangs.AnyAsync(x => x.Id == id));
    }
}
