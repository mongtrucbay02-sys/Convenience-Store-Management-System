using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// NH-03 is supplier stop/delete, not the NH-06 stock-confirmation use case.
// The inherited fixture refuses non-loopback databases and creates one database per test.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Nh03_StopWithoutHistory_PreservesSupplierAndUpdatesFilteredLists()
    {
        var (id, version) = await Nh03Supplier();
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(client, "/NhaCungCap");

        using (var response = await Nh03Stop(client, token, id, delete: false))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        await using (var db = Db())
        {
            var row = await db.NhaCungCaps.AsNoTracking().SingleAsync();
            Assert.Equal(id, row.Id);
            Assert.Equal("NCC kiểm thử NH-03", row.Ten);
            Assert.Equal("NGUNG_HOP_TAC", row.TrangThai);
            Assert.Equal(version + 1, row.PhienBan);
            Assert.Empty(await db.PhieuNhaps.ToListAsync());
        }
        var active = WebUtility.HtmlDecode(await client.GetStringAsync("/NhaCungCap?status=HOAT_DONG"));
        var stopped = WebUtility.HtmlDecode(await client.GetStringAsync("/NhaCungCap?status=NGUNG_HOP_TAC"));
        Assert.DoesNotContain("NCC kiểm thử NH-03", active);
        Assert.Contains("NCC kiểm thử NH-03", stopped);
    }

    [Fact]
    public async Task Nh03_DeleteUnusedSupplier_RemovesOnlyRequestedSupplier()
    {
        var (id, _) = await Nh03Supplier();
        await using (var db = Db())
            await db.ChayAsync("INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES ('NCC-KEEP','NCC giữ lại','0901111223')", default);
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(client, "/NhaCungCap");

        using (var response = await Nh03Stop(client, token, id, delete: true))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        await using var final = Db();
        var remaining = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal("NCC-KEEP", remaining.Ma);
        Assert.Equal("HOAT_DONG", remaining.TrangThai);
        Assert.Empty(await final.PhieuNhaps.ToListAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Nh03_DraftReceiptBlocksStopAndDelete_WithoutChangingHistory(bool delete)
    {
        var (id, version) = await Nh03Supplier();
        var receipt = await Nh03Receipt(id, "NHAP");
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(client, "/NhaCungCap");

        using (var response = await Nh03Stop(client, token, id, delete))
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        await using var final = Db();
        var supplier = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal("HOAT_DONG", supplier.TrangThai);
        Assert.Equal(version, supplier.PhienBan);
        var draft = await final.PhieuNhaps.AsNoTracking().SingleAsync();
        Assert.Equal(receipt, draft.Id);
        Assert.Equal(id, draft.NhaCungCapId);
        Assert.Equal("NHAP", draft.TrangThai);
        Assert.Equal(0, draft.TongTien);
    }

    [Fact]
    public async Task Nh03_ConfirmedHistoryAllowsStopButPreventsDeletion()
    {
        var (id, version) = await Nh03Supplier();
        var receipt = await Nh03Receipt(id, "DA_NHAP_KHO");
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(client, "/NhaCungCap");

        using (var delete = await Nh03Stop(client, token, id, delete: true))
            Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        await using (var unchanged = Db())
        {
            var supplier = await unchanged.NhaCungCaps.AsNoTracking().SingleAsync();
            Assert.Equal("HOAT_DONG", supplier.TrangThai);
            Assert.Equal(version, supplier.PhienBan);
        }
        using (var stop = await Nh03Stop(client, token, id, delete: false))
            Assert.Equal(HttpStatusCode.Redirect, stop.StatusCode);
        using (var deleteStopped = await Nh03Stop(client, token, id, delete: true))
            Assert.Equal(HttpStatusCode.Conflict, deleteStopped.StatusCode);

        await using var final = Db();
        var retained = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal("NGUNG_HOP_TAC", retained.TrangThai);
        Assert.Equal(version + 1, retained.PhienBan);
        var historical = await final.PhieuNhaps.AsNoTracking().SingleAsync();
        Assert.Equal(receipt, historical.Id);
        Assert.Equal(id, historical.NhaCungCapId);
        Assert.Equal("DA_NHAP_KHO", historical.TrangThai);
        Assert.Equal(0, historical.TongTien);
    }

    [Theory]
    [InlineData("TN", false)]
    [InlineData("TN", true)]
    [InlineData("NK", false)]
    [InlineData("NK", true)]
    public async Task Nh03_StaffCannotStopOrDeleteSupplier_EvenWithValidCsrf(string role, bool delete)
    {
        var (id, version) = await Nh03Supplier();
        if (role == "NK")
        {
            await using var setup = Db();
            await setup.ChayAsync("""
                INSERT INTO tai_khoan(ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                VALUES ('pg_warehouse',@hash,'Kho kiểm thử NH-03',3,FALSE)
                """, default, ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), Password)));
        }
        var address = await StartWeb();
        using var client = await Nh03Client(address, role == "TN" ? "pg_cashier" : "pg_warehouse");
        var token = await Nh03Token(client, role == "TN" ? "/Pos" : "/NhaCungCap/Sua");

        using (var response = await Nh03Stop(client, token, id, delete))
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        await using var final = Db();
        var unchanged = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal(id, unchanged.Id);
        Assert.Equal("HOAT_DONG", unchanged.TrangThai);
        Assert.Equal(version, unchanged.PhienBan);
    }

    [Fact]
    public async Task Nh03_MissingCsrfIsRejected_AndUnknownSupplierDoesNotMutateExistingData()
    {
        var (id, version) = await Nh03Supplier();
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var token = await Nh03Token(client, "/NhaCungCap");

        using (var missingCsrf = await client.PostAsync($"/NhaCungCap/{id}/Ngung",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["delete"] = "true" })))
            Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);
        using (var missingSupplier = await Nh03Stop(client, token, 9000000000001, delete: true))
            Assert.Equal(HttpStatusCode.NotFound, missingSupplier.StatusCode);

        await using var final = Db();
        var unchanged = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal(id, unchanged.Id);
        Assert.Equal("HOAT_DONG", unchanged.TrangThai);
        Assert.Equal(version, unchanged.PhienBan);
    }

    [Fact]
    public async Task Nh02_CashierCannotCreateOrEditSupplier_EvenWithValidCsrf()
    {
        var (id, version) = await Nh03Supplier();
        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_cashier");
        var token = await Nh03Token(client, "/Pos");
        foreach (var target in new[] { 0L, id })
        {
            using var response = await client.PostAsync("/NhaCungCap/Sua", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = token,
                    ["Id"] = target.ToString(), ["Version"] = version.ToString(),
                    ["Name"] = "Thu ngân không được sửa", ["Phone"] = "0901111224"
                }));
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        await using var final = Db();
        var unchanged = await final.NhaCungCaps.AsNoTracking().SingleAsync();
        Assert.Equal(id, unchanged.Id);
        Assert.Equal("NCC kiểm thử NH-03", unchanged.Ten);
        Assert.Equal("0901111222", unchanged.SoDienThoai);
        Assert.Equal(version, unchanged.PhienBan);
    }

    private async Task<(long Id, long Version)> Nh03Supplier()
    {
        await using var db = Db();
        var id = await db.InsertIdAsync("""
            INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai)
            VALUES ('NCC-QA-03','NCC kiểm thử NH-03','0901111222')
            """, default);
        var row = await db.NhaCungCaps.AsNoTracking().SingleAsync(supplier => supplier.Id == id);
        return (id, row.PhienBan);
    }

    private async Task<long> Nh03Receipt(long supplier, string status)
    {
        await using var db = Db();
        return await db.InsertIdAsync("""
            INSERT INTO phieu_nhap(ma_phieu,nha_cung_cap_id,ngay_nhap,trang_thai,tong_tien,
                nguoi_lap_id,nguoi_xac_nhan_id,xac_nhan_luc)
            VALUES ('PN-QA-NH03',@supplier,CURRENT_DATE,@status,0,1,
                CASE WHEN @status='DA_NHAP_KHO' THEN 1 END,
                CASE WHEN @status='DA_NHAP_KHO' THEN NOW() END)
            """, default, ("@supplier", supplier), ("@status", status));
    }

    private static async Task<HttpClient> Nh03Client(Uri address, string username)
    {
        var client = new HttpClient(new HttpClientHandler
        {
            CookieContainer = new CookieContainer(), AllowAutoRedirect = false
        }) { BaseAddress = address };
        using var login = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { tenDangNhap = username, matKhau = Password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        return client;
    }

    private static async Task<string> Nh03Token(HttpClient client, string page)
    {
        using var response = await client.GetAsync(page);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(token.Success, "The authenticated page must supply a valid antiforgery token.");
        return WebUtility.HtmlDecode(token.Groups[1].Value);
    }

    private static Task<HttpResponseMessage> Nh03Stop(HttpClient client, string token, long id, bool delete) =>
        client.PostAsync($"/NhaCungCap/{id}/Ngung", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token, ["delete"] = delete ? "true" : "false"
        }));
}
