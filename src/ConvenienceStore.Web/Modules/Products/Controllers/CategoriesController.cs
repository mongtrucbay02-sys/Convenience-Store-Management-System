using System.Data;
using System.Data.Common;
using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Products.DTOs;
using ConvenienceStore.Web.Modules.Products.Models;
using ConvenienceStore.Web.Modules.Products.Services;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConvenienceStore.Web.Modules.Products.Controllers;

/// <summary>Trang quản lý danh mục (Razor MVC) cho SP-07 → SP-09.</summary>
[Authorize(Policy = MaQuyen.SanPhamXem)] // mức tối thiểu; action ghi/đổi giá yêu cầu thêm quyền riêng
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CategoriesController(
    ICategoryService categories,
    CategoryMutationService mutations,
    CategoryRemovalService removal,
    ILogger<CategoriesController> logger) : Controller
{
    private const string ViewRoot = "~/Modules/Products/Views/Categories/";

    // ---------- SP-07: danh sách ----------

    [HttpGet("/Categories")]
    public async Task<IActionResult> Index([FromQuery] CategoryListQuery query, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid || !query.IsValid)
            return ListError(400, "Trang và số dòng phải là số nguyên dương trong phạm vi cho phép.");
        try
        {
            return View(ViewRoot + "Index.cshtml",
                await categories.GetCategoriesAsync(query with { Size = query.NormalizedSize }, ct));
        }
        catch (Exception ex) when (ex is DbException or DataException)
        {
            logger.LogError(ex, "Không tải được danh sách danh mục.");
            return ListError(503, "Chưa tải được danh mục. Vui lòng thử lại.");
        }
    }

    // ---------- SP-08: thêm / sửa ----------

    [HttpGet("/Categories/Create"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public IActionResult Create() =>
        User.DangPhaiDoiMatKhau() ? Forbid() : View(ViewRoot + "Edit.cshtml", new CategoryEditModel());

    [HttpPost("/Categories/Create"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ten,MoTa,KhongDoiTra")] CategoryEditModel model, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid) { Response.StatusCode = 422; return View(ViewRoot + "Edit.cshtml", model); }
        return CompleteSave(model, await mutations.CreateAsync(new(model.Ten, model.MoTa, model.KhongDoiTra), ct));
    }

    [HttpGet("/Categories/{id}/Edit"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Edit(long id, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        var x = await mutations.FindAsync(id, ct);
        if (x is null) return NotFound();
        return View(ViewRoot + "Edit.cshtml",
            new CategoryEditModel { Id = x.Id, Ten = x.Ten, MoTa = x.MoTa, KhongDoiTra = x.KhongDoiTra, PhienBan = x.PhienBan });
    }

    [HttpPost("/Categories/{id}/Edit"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind("Ten,MoTa,KhongDoiTra,PhienBan")] CategoryEditModel model, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        model.Id = id;
        if (!ModelState.IsValid) { Response.StatusCode = 422; return View(ViewRoot + "Edit.cshtml", model); }
        return CompleteSave(model, await mutations.UpdateAsync(id, new(model.Ten, model.MoTa, model.KhongDoiTra, model.PhienBan), ct));
    }

    // ---------- SP-09: xóa / ẩn ----------

    [HttpGet("/Categories/{id}/Delete"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public Task<IActionResult> Delete(long id, CancellationToken ct) => RenderRemoval(id, false, null, ct);

    [HttpGet("/Categories/{id}/Hide"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public Task<IActionResult> Hide(long id, CancellationToken ct) => RenderRemoval(id, true, null, ct);

    [HttpPost("/Categories/{id}/Delete"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(long id, CategoryRemovalCommand input, CancellationToken ct) => ExecuteRemoval(id, false, input, ct);

    [HttpPost("/Categories/{id}/Hide"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public Task<IActionResult> Hide(long id, CategoryRemovalCommand input, CancellationToken ct) => ExecuteRemoval(id, true, input, ct);

    private async Task<IActionResult> ExecuteRemoval(long id, bool hide, CategoryRemovalCommand input, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            try
            {
                CategoriesApiController.RequireRemoved(
                    hide ? await removal.HideAsync(id, input, ct) : await removal.DeleteAsync(id, input, ct), id);
                return Redirect("/Categories");
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409 or 404)
            {
                Response.StatusCode = ex.MaHttp; ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return await RenderRemoval(id, hide, input, ct);
    }

    private async Task<IActionResult> RenderRemoval(long id, bool hide, CategoryRemovalCommand? input, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        var row = await removal.PreviewAsync(id, ct);
        if (row is null) return NotFound("Danh mục không còn tồn tại.");
        ViewData["Hide"] = hide;
        ViewData["Command"] = input ?? new() { PhienBan = row.PhienBan };
        return View(ViewRoot + "Removal.cshtml", row);
    }

    // ---------- Hàm dùng chung ----------

    private IActionResult CompleteSave(CategoryEditModel model, CategoryMutationResult r)
    {
        if (r.Status == CategoryMutationStatus.Success) return Redirect("/Categories");
        Response.StatusCode = r.Status switch
        {
            CategoryMutationStatus.NotFound => 404,
            CategoryMutationStatus.Invalid => 422,
            _ => 409
        };
        ModelState.AddModelError(string.Empty, r.Error ?? (r.Status == CategoryMutationStatus.Conflict
            ? "Dữ liệu đã thay đổi. Tải lại trước khi lưu."
            : "Tên trùng hoặc danh mục không tồn tại."));
        return View(ViewRoot + "Edit.cshtml", model);
    }

    private IActionResult ListError(int status, string message)
    {
        Response.StatusCode = status; ViewData["ListError"] = message;
        return View(ViewRoot + "Index.cshtml", new PagedResultDto<CategoryListItemDto>([], 0, 1, 20));
    }
}
