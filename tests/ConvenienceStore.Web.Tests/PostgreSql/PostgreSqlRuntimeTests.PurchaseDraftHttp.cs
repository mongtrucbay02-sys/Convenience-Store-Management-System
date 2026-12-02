using System.Net;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// WR-06 / NH-04: HTTP draft edits and terminal transitions against disposable loopback PG17.
// Real login cookie + antiforgery token; never connects to a shared Supabase instance.
public sealed partial class PostgreSqlRuntimeTests
{
    [Fact]
    public async Task Wr06_HttpEditDraft_RejectsStaleVersion_AndCancelledReceiptCannotMoveStock()
    {
        var product = await Product(stock: 8);
        long supplierId;
        await using (var db = Db())
            supplierId = await db.InsertIdAsync(
                "INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES('NCC-WR06','NCC edit draft HTTP','0909876546')",
                default);

        var address = await StartWeb();
        using var client = await Nh03Client(address, "pg_admin");
        var createToken = await Nh03Token(client, "/NhapHang/Tao");
        using (var create = await client.PostAsync("/NhapHang/Tao",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = createToken,
                ["SupplierId"] = supplierId.ToString(),
                ["SupplierDocument"] = "WR06-DRAFT",
                ["Lines[0].ProductId"] = product.ToString(),
                ["Lines[0].Quantity"] = "4",
                ["Lines[0].UnitCost"] = "9000"
            })))
            Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);

        long id, version;
        await using (var db = Db())
        {
            var receipt = await db.PhieuNhaps.AsNoTracking().SingleAsync();
            Assert.Equal("NHAP", receipt.TrangThai);
            Assert.Equal(36000L, receipt.TongTien);
            id = receipt.Id;
            version = receipt.PhienBan;
        }

        var editToken = await Nh03Token(client, $"/NhapHang/{id}/Sua");
        Task<HttpResponseMessage> Edit(long claimedVersion, int quantity) =>
            client.PostAsync($"/NhapHang/{id}/Sua", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = editToken,
                    ["Version"] = claimedVersion.ToString(),
                    ["SupplierId"] = supplierId.ToString(),
                    ["SupplierDocument"] = "WR06-EDIT",
                    ["Lines[0].ProductId"] = product.ToString(),
                    ["Lines[0].Quantity"] = quantity.ToString(),
                    ["Lines[0].UnitCost"] = "9000"
                }));

        using (var edited = await Edit(version, 2))
            Assert.Equal(HttpStatusCode.Redirect, edited.StatusCode);
        await using (var db = Db())
        {
            var receipt = await db.PhieuNhaps.AsNoTracking().Include(r => r.CtPhieuNhaps).SingleAsync();
            Assert.Equal("NHAP", receipt.TrangThai);
            Assert.Equal(version + 1, receipt.PhienBan);
            Assert.Equal(18000L, receipt.TongTien);
            Assert.Equal(2L, Assert.Single(receipt.CtPhieuNhaps).SoLuong);
        }

        using (var stale = await Edit(version, 7))
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);

        using (var missingCsrf = await client.PostAsync($"/NhapHang/{id}/Huy",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["reason"] = "No token" })))
            Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);

        var cancelToken = await Nh03Token(client, $"/NhapHang/{id}");
        using (var cancel = await client.PostAsync($"/NhapHang/{id}/Huy",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = cancelToken,
                ["reason"] = "Hủy trước khi nhập kho"
            })))
            Assert.Equal(HttpStatusCode.Redirect, cancel.StatusCode);

        // A terminal draft must reject both another edit and an attempted stock confirmation.
        using (var afterCancelEdit = await Edit(version + 1, 9))
            Assert.Equal(HttpStatusCode.Conflict, afterCancelEdit.StatusCode);
        using (var confirm = await client.PostAsync($"/NhapHang/{id}/XacNhan",
            new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = cancelToken
            })))
            Assert.Equal(HttpStatusCode.Redirect, confirm.StatusCode);

        await using var verify = Db();
        var final = await verify.PhieuNhaps.AsNoTracking().Include(r => r.CtPhieuNhaps).SingleAsync();
        Assert.Equal("DA_HUY", final.TrangThai);
        Assert.Equal(version + 2, final.PhienBan);
        Assert.Equal("Hủy trước khi nhập kho", final.LyDoHuy);
        Assert.Equal(18000L, final.TongTien);
        Assert.Equal(2L, Assert.Single(final.CtPhieuNhaps).SoLuong);
        Assert.Equal(8, (await verify.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Empty(await verify.TheKhos.AsNoTracking().ToListAsync());
        Assert.Empty(await verify.HoaDons.AsNoTracking().ToListAsync());
    }
}
