using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Products.DTOs;
using ConvenienceStore.Web.Modules.Products.Services;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConvenienceStore.Web.Modules.Products.Controllers;

/// <summary>
/// REST API của module Sản phẩm (SP-01 → SP-06), tài nguyên <c>/api/v1/products</c>.
/// Mỗi action khai báo quyền riêng: xem (SanPhamXem), sửa (SanPhamSua), giá & vòng đời (SanPhamGiaDanhMuc).
/// Controller chỉ nhận/trả HTTP; toàn bộ quy tắc nghiệp vụ nằm ở các service.
/// </summary>
[ApiController]
[Route("api/v1/products")]
[Tags("SP")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProductsApiController(
    ProductReadService reader,
    ProductDetailService details,
    ProductCreationService creator,
    ProductEditService editor,
    ProductImageService images,
    ProductPricingService pricing,
    ProductLifecycleService lifecycle) : ControllerBase
{
    // ---------- SP-01: danh sách, tìm kiếm, lọc ----------

    [HttpGet, Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> List([FromQuery] ProductListQuery query, CancellationToken ct)
    {
        ValidateKeys(Request.Query.Keys);
        return Ok(await reader.ListAsync(query, User.LayMaVaiTro(), ct));
    }

    /// <summary>Chỉ chấp nhận các tham số lọc đã khai báo trong <see cref="ProductListQuery.AllowedParameters"/>.</summary>
    internal static void ValidateKeys(IEnumerable<string> keys)
    {
        var invalid = keys.Where(x => !ProductListQuery.AllowedParameters.Contains(x))
            .Select(x => new LoiTruong(x, "Bộ lọc không được hỗ trợ.")).ToArray();
        if (invalid.Length > 0) throw LoiNghiepVu.DuLieuKhongHopLe(invalid);
    }

    // ---------- SP-02: chi tiết & lịch sử giá ----------

    [HttpGet("{id}"), Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> Get(long id, CancellationToken ct) =>
        Ok(await details.FindAsync(id, User.LayMaVaiTro(), ct));

    [HttpGet("{id}/prices"), Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> Prices(long id, [FromQuery] ProductPricesQuery query, CancellationToken ct)
    {
        if (Request.Query.Keys.Any(x => !new[] { "page", "size", "daLenLich" }.Contains(x, StringComparer.OrdinalIgnoreCase)))
            throw LoiNghiepVu.DuLieuKhongHopLe("query", "Bộ lọc không được hỗ trợ.");
        return Ok(await details.PricesAsync(id, query, User.LayMaVaiTro(), ct));
    }

    // ---------- SP-03 / SP-04: thêm, sửa, ảnh ----------

    [HttpPost, Authorize(Policy = MaQuyen.SanPhamSua)]
    public async Task<IActionResult> Create(ProductCreateDto input, CancellationToken ct)
    {
        var row = await creator.CreateAsync(input, ActorId, User.LayMaVaiTro(), ct);
        return Created("/api/v1/products/" + row.Id, row);
    }

    [HttpPut("{id}"), Authorize(Policy = MaQuyen.SanPhamSua)]
    public async Task<IActionResult> Update(long id, ProductEditDto input, CancellationToken ct) =>
        Ok(await editor.UpdateAsync(id, input, User.LayMaVaiTro(), ct));

    [HttpPost("{id}/image"), Authorize(Policy = MaQuyen.SanPhamSua), RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(long id, [FromForm] IFormFile? image, [FromForm] long phienBan, CancellationToken ct) =>
        Ok(await images.SetAsync(id, phienBan, image, User.LayMaVaiTro(), ct));

    // ---------- SP-05: giá bán ----------

    [HttpGet("{id}/prices/{priceId}"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> GetPrice(long id, long priceId, CancellationToken ct) =>
        Ok(await pricing.FindAsync(id, priceId, User.LayMaVaiTro(), ct));

    [HttpPost("{id}/prices"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> CreatePrice(long id, ProductPriceChangeDto input, CancellationToken ct)
    {
        var row = await pricing.CreateAsync(id, input, ActorId, User.LayMaVaiTro(), ct);
        return Created($"/api/v1/products/{id}/prices/{row.Id}", row);
    }

    [HttpPost("{id}/prices/{priceId}/cancel"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> CancelPrice(long id, long priceId, ProductPriceCancelDto input, CancellationToken ct) =>
        Ok(await pricing.CancelAsync(id, priceId, input, ActorId, User.LayMaVaiTro(), ct));

    // ---------- SP-06: ngừng / mở bán lại / xóa ----------

    [HttpGet("{id}/lifecycle"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> LifecyclePreview(long id, CancellationToken ct) =>
        Ok(await lifecycle.PreviewAsync(id, User.LayMaVaiTro(), ct));

    [HttpPost("{id}/discontinue"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Discontinue(long id, ProductLifecycleCommand input, CancellationToken ct) =>
        Ok(await ExecuteLifecycle(id, ProductLifecycleOperation.Discontinue, input, ct));

    [HttpPost("{id}/reactivate"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Reactivate(long id, ProductLifecycleCommand input, CancellationToken ct) =>
        Ok(await ExecuteLifecycle(id, ProductLifecycleOperation.Reactivate, input, ct));

    [HttpDelete("{id}"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Delete(long id, ProductLifecycleCommand input, CancellationToken ct)
    {
        await ExecuteLifecycle(id, ProductLifecycleOperation.Delete, input, ct);
        return NoContent();
    }

    private Task<ProductLifecyclePreview> ExecuteLifecycle(long id, ProductLifecycleOperation operation, ProductLifecycleCommand input, CancellationToken ct) =>
        lifecycle.ExecuteAsync(id, operation, input, ActorId, User.LayMaVaiTro(), ct);

    private long ActorId => checked((long)User.LayTaiKhoanId());
}
