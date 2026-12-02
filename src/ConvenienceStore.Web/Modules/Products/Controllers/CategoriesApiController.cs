using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Products.DTOs;
using ConvenienceStore.Web.Modules.Products.Services;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConvenienceStore.Web.Modules.Products.Controllers;

/// <summary>REST API danh mục (SP-07 xem, SP-08 thêm/sửa, SP-09 xóa/ẩn), tài nguyên <c>/api/v1/categories</c>.</summary>
[Authorize(Policy = MaQuyen.SanPhamXem)] // mức tối thiểu; action ghi/đổi giá yêu cầu thêm quyền riêng
[ApiController]
[Route("api/v1/categories")]
[Tags("SP")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CategoriesApiController(
    ICategoryService categories,
    CategoryMutationService mutations,
    CategoryRemovalService removal) : ControllerBase
{
    // ---------- SP-07 ----------

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<CategoryListItemDto>>> GetCategories(
        [FromQuery] CategoryListQuery query, CancellationToken cancellationToken)
    {
        if (!query.IsValid)
        {
            return BadRequest(new PhanHoiLoi(MaLoiChung.YeuCauKhongHopLe,
                "Trang và số dòng phải là số nguyên dương trong phạm vi cho phép.",
                null, HttpContext?.TraceIdentifier ?? string.Empty));
        }
        var effectiveQuery = query.Size > 100 ? query with { Size = query.NormalizedSize } : query;
        return Ok(await categories.GetCategoriesAsync(effectiveQuery, cancellationToken));
    }

    // ---------- SP-08 ----------

    [HttpGet("{id}"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Get(long id, CancellationToken ct) =>
        Ok(await mutations.FindAsync(id, ct) ?? throw LoiNghiepVu.KhongTimThay("Danh mục không còn tồn tại."));

    [HttpPost, Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Create(CategoryMutationDto input, CancellationToken ct)
    {
        var row = RequireSaved(await mutations.CreateAsync(input, ct));
        return CreatedAtAction(nameof(Get), new { id = row.Id }, row);
    }

    [HttpPut("{id}"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Update(long id, CategoryUpdateDto input, CancellationToken ct) =>
        Ok(RequireSaved(await mutations.UpdateAsync(id, input, ct)));

    // ---------- SP-09 ----------

    [HttpGet("{id}/removal"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> RemovalPreview(long id, CancellationToken ct) =>
        Ok(await removal.PreviewAsync(id, ct) ?? throw LoiNghiepVu.KhongTimThay("Danh mục không còn tồn tại."));

    [HttpDelete("{id}"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Delete(long id, CategoryRemovalCommand input, CancellationToken ct)
    {
        RequireRemoved(await removal.DeleteAsync(id, input, ct), id);
        return NoContent();
    }

    [HttpPost("{id}/hide"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Hide(long id, CategoryRemovalCommand input, CancellationToken ct) =>
        Ok(RequireRemoved(await removal.HideAsync(id, input, ct), id));

    // ---------- Chuyển kết quả service thành lỗi HTTP thống nhất ----------

    internal static CategoryDetailsDto RequireSaved(CategoryMutationResult result) => result.Status switch
    {
        CategoryMutationStatus.Success => result.Category!,
        CategoryMutationStatus.Invalid => throw LoiNghiepVu.DuLieuKhongHopLe(
            result.Error?.StartsWith("MoTa") == true ? "moTa" : result.Error?.Contains("PhienBan") == true ? "phienBan" : "ten",
            result.Error ?? "Dữ liệu không hợp lệ."),
        CategoryMutationStatus.Duplicate => throw LoiNghiepVu.XungDot(MaLoiChung.TrungDuLieu, "Tên danh mục đã tồn tại."),
        CategoryMutationStatus.Conflict => throw LoiNghiepVu.XungDot(MaLoiChung.XungDotDuLieu, ThongBaoLoi.XungDotDuLieu),
        _ => throw LoiNghiepVu.KhongTimThay("Danh mục không còn tồn tại.")
    };

    internal static CategoryRemovalPreviewDto? RequireRemoved(CategoryRemovalResult result, long id) => result.Status switch
    {
        CategoryRemovalStatus.Success => result.Preview,
        CategoryRemovalStatus.Invalid => throw LoiNghiepVu.DuLieuKhongHopLe("id", "ID và phiên bản phải lớn hơn 0."),
        CategoryRemovalStatus.Conflict => throw LoiNghiepVu.XungDot(MaLoiChung.XungDotDuLieu, ThongBaoLoi.XungDotDuLieu),
        CategoryRemovalStatus.Referenced => throw LoiNghiepVu.XungDot("DANH_MUC_DANG_SU_DUNG",
            "Danh mục còn tham chiếu. Hãy chuyển sản phẩm sang danh mục khác hoặc ẩn danh mục.",
            new { result.Preview?.SoSanPham, result.Preview?.SoSanPhamDangKinhDoanh, result.Preview?.CoPhieuKiemKe, chuyenSanPhamUrl = $"/Products?danhMucId={id}" }),
        _ => throw LoiNghiepVu.KhongTimThay("Danh mục không còn tồn tại.")
    };
}
