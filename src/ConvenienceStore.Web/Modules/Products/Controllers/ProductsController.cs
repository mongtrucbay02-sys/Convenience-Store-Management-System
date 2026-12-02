using System.Data.Common;
using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Products.DTOs;
using ConvenienceStore.Web.Modules.Products.Models;
using ConvenienceStore.Web.Modules.Products.Services;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConvenienceStore.Web.Modules.Products.Controllers;

/// <summary>
/// Trang quản lý sản phẩm (Razor MVC) cho SP-01 → SP-06.
/// Dùng chung service với <see cref="ProductsApiController"/>; chỉ khác ở cách trả kết quả (View thay vì JSON).
/// </summary>
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProductsController(
    ProductReadService reader,
    ProductDetailService details,
    ProductCreationService creator,
    ProductEditService editor,
    ProductImageService images,
    ProductPricingService pricing,
    ProductLifecycleService lifecycle,
    ICategoryService categories,
    ILogger<ProductsController> logger) : Controller
{
    private const string ViewRoot = "~/Modules/Products/Views/Management/";

    // ---------- SP-01: danh sách ----------

    [HttpGet("/Products"), Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> Index([FromQuery] ProductListQuery query, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        ViewData["Query"] = query;
        try
        {
            if (!ModelState.IsValid) return ListError(400, "Bộ lọc không đúng kiểu dữ liệu.");
            ProductsApiController.ValidateKeys(Request.Query.Keys);
            var result = await reader.ListAsync(query, User.LayMaVaiTro(), ct);
            ViewData["Categories"] = await AllCategoriesAsync(ct);
            return View(ViewRoot + "Index.cshtml", result);
        }
        catch (LoiNghiepVu ex) { return ListError(ex.MaHttp, ex.Message); }
        catch (DbException ex)
        {
            logger.LogError(ex, "Không tải được danh sách sản phẩm.");
            return ListError(503, "Chưa tải được sản phẩm. Vui lòng thử lại.");
        }
    }

    // ---------- SP-02: chi tiết, bảng giá ----------

    [HttpGet("/Products/{id}"), Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> Details(long id, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        try { return View(ViewRoot + "Details.cshtml", await details.FindAsync(id, User.LayMaVaiTro(), ct)); }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { Response.StatusCode = 404; ViewData["DetailError"] = ex.Message; }
        catch (DbException ex)
        {
            logger.LogError(ex, "Không tải được chi tiết sản phẩm {ProductId}", id);
            Response.StatusCode = 503; ViewData["DetailError"] = "Chưa tải được sản phẩm. Vui lòng thử lại.";
        }
        return View(ViewRoot + "Details.cshtml");
    }

    [HttpGet("/Products/{id}/Prices"), Authorize(Policy = MaQuyen.SanPhamXem)]
    public async Task<IActionResult> Prices(long id, [FromQuery] ProductPricesQuery query, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        ViewData["ProductId"] = id; ViewData["ScheduledOnly"] = query.DaLenLich;
        try
        {
            if (!ModelState.IsValid) return PriceListError(400, "Bộ lọc không đúng kiểu dữ liệu.");
            return View(ViewRoot + "Prices.cshtml", await details.PricesAsync(id, query, User.LayMaVaiTro(), ct));
        }
        catch (LoiNghiepVu ex) { return PriceListError(ex.MaHttp, ex.Message); }
        catch (DbException ex)
        {
            logger.LogError(ex, "Không tải được giá sản phẩm {ProductId}", id);
            return PriceListError(503, "Chưa tải được giá. Vui lòng thử lại.");
        }
    }

    // ---------- SP-03: thêm sản phẩm ----------

    [HttpGet("/Products/Create"), Authorize(Policy = MaQuyen.SanPhamSua)]
    public async Task<IActionResult> Create(bool compact = false, CancellationToken ct = default)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        ViewData["Categories"] = await ActiveCategoriesAsync(ct);
        return View(ViewRoot + "Create.cshtml", new ProductCreateModel { Compact = compact });
    }

    [HttpPost("/Products/Create"), Authorize(Policy = MaQuyen.SanPhamSua), ValidateAntiForgeryToken, RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Create([Bind("Ma,TenSanPham,DanhMucId,DonViTinh,GiaBan,NguongToiThieu,MoTa,Compact,Anh")] ProductCreateModel model, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            string? imageUrl = null;
            try
            {
                var input = ProductCreationService.Normalize(model.ToRequest());
                if (model.Anh is not null) imageUrl = await images.StoreAsync(model.Anh, ct);
                var id = await creator.CreateIdAsync(input, ActorId, User.LayMaVaiTro(), ct, imageUrl);
                return Redirect("/Products/" + id);
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409)
            {
                if (imageUrl is not null) images.Remove(imageUrl);
                AddErrors(ex);
            }
        }
        ViewData["Categories"] = await ActiveCategoriesAsync(ct);
        return View(ViewRoot + "Create.cshtml", model);
    }

    // ---------- SP-04: sửa sản phẩm ----------

    [HttpGet("/Products/{id}/Edit"), Authorize(Policy = MaQuyen.SanPhamSua)]
    public async Task<IActionResult> Edit(long id, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        try
        {
            var row = await details.FindAsync(id, User.LayMaVaiTro(), ct);
            ViewData["Categories"] = await AllCategoriesAsync(ct);
            return View(ViewRoot + "Edit.cshtml", new ProductEditModel
            {
                Id = id, TenSanPham = row.TenSanPham, DanhMucId = row.DanhMucId, DonViTinh = row.DonViTinh,
                MoTa = row.MoTa, NguongToiThieu = row.NguongToiThieu, PhienBan = row.PhienBan
            });
        }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
    }

    [HttpPost("/Products/{id}/Edit"), Authorize(Policy = MaQuyen.SanPhamSua), ValidateAntiForgeryToken, RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Edit(long id, [Bind("TenSanPham,DanhMucId,DonViTinh,MoTa,NguongToiThieu,PhienBan,Anh")] ProductEditModel model, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        model.Id = id;
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            string? imageUrl = null;
            try
            {
                var input = ProductEditService.Normalize(model.ToRequest());
                if (model.Anh is not null) imageUrl = await images.StoreAsync(model.Anh, ct);
                await editor.ApplyAsync(id, input, User.LayMaVaiTro(), ct, imageUrl);
                return Redirect("/Products/" + id);
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409 or 404)
            {
                if (imageUrl is not null) images.Remove(imageUrl);
                AddErrors(ex);
            }
        }
        ViewData["Categories"] = await AllCategoriesAsync(ct);
        return View(ViewRoot + "Edit.cshtml", model);
    }

    // ---------- SP-05: đổi giá, hủy giá đã lên lịch ----------

    [HttpGet("/Products/{id}/Price"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> Price(long id, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        try
        {
            var row = await details.FindAsync(id, User.LayMaVaiTro(), ct);
            ViewData["Product"] = row;
            return View(ViewRoot + "Price.cshtml", new ProductPriceModel { Id = id, PhienBan = row.PhienBan });
        }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
    }

    [HttpPost("/Products/{id}/Price"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public async Task<IActionResult> Price(long id, [Bind("GiaBan,HieuLucTu,PhienBan,XacNhanDuoiGiaVon")] ProductPriceModel model, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        model.Id = id;
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            try
            {
                await pricing.CreateAsync(id, model.ToRequest(), ActorId, User.LayMaVaiTro(), ct);
                return Redirect($"/Products/{id}/Price");
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409 or 404) { AddErrors(ex); }
        }
        try { ViewData["Product"] = await details.FindAsync(id, User.LayMaVaiTro(), ct); }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
        return View(ViewRoot + "Price.cshtml", model);
    }

    [HttpGet("/Products/{id}/Prices/{priceId}/Cancel"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public async Task<IActionResult> CancelPrice(long id, long priceId, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        try { return View(ViewRoot + "CancelPrice.cshtml", await pricing.FindAsync(id, priceId, User.LayMaVaiTro(), ct)); }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
    }

    [HttpPost("/Products/{id}/Prices/{priceId}/Cancel"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelPrice(long id, long priceId, [Bind("PhienBan")] ProductPriceCancelDto input, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            try
            {
                await pricing.CancelAsync(id, priceId, input, ActorId, User.LayMaVaiTro(), ct);
                return Redirect($"/Products/{id}/Price");
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409 or 404)
            {
                Response.StatusCode = ex.MaHttp; ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        try { return View(ViewRoot + "CancelPrice.cshtml", (await pricing.FindAsync(id, priceId, User.LayMaVaiTro(), ct)) with { PhienBan = input.PhienBan }); }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
    }

    // ---------- SP-06: ngừng kinh doanh / mở bán lại / xóa ----------

    [HttpGet("/Products/{id}/Discontinue"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public Task<IActionResult> Discontinue(long id, CancellationToken ct) => RenderLifecycle(id, ProductLifecycleOperation.Discontinue, null, ct);

    [HttpGet("/Products/{id}/Reactivate"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public Task<IActionResult> Reactivate(long id, CancellationToken ct) => RenderLifecycle(id, ProductLifecycleOperation.Reactivate, null, ct);

    [HttpGet("/Products/{id}/Delete"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc)]
    public Task<IActionResult> Delete(long id, CancellationToken ct) => RenderLifecycle(id, ProductLifecycleOperation.Delete, null, ct);

    [HttpPost("/Products/{id}/Discontinue"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public Task<IActionResult> Discontinue(long id, ProductLifecycleCommand input, CancellationToken ct) => ExecuteLifecycle(id, ProductLifecycleOperation.Discontinue, input, ct);

    [HttpPost("/Products/{id}/Reactivate"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public Task<IActionResult> Reactivate(long id, ProductLifecycleCommand input, CancellationToken ct) => ExecuteLifecycle(id, ProductLifecycleOperation.Reactivate, input, ct);

    [HttpPost("/Products/{id}/Delete"), Authorize(Policy = MaQuyen.SanPhamGiaDanhMuc), ValidateAntiForgeryToken]
    public Task<IActionResult> Delete(long id, ProductLifecycleCommand input, CancellationToken ct) => ExecuteLifecycle(id, ProductLifecycleOperation.Delete, input, ct);

    private async Task<IActionResult> ExecuteLifecycle(long id, ProductLifecycleOperation operation, ProductLifecycleCommand input, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        if (!ModelState.IsValid) Response.StatusCode = 422;
        else
        {
            try
            {
                await lifecycle.ExecuteAsync(id, operation, input, ActorId, User.LayMaVaiTro(), ct);
                return Redirect(operation == ProductLifecycleOperation.Delete ? "/Products" : $"/Products/{id}");
            }
            catch (LoiNghiepVu ex) when (ex.MaHttp is 422 or 409 or 404)
            {
                Response.StatusCode = ex.MaHttp; ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return await RenderLifecycle(id, operation, input, ct);
    }

    private async Task<IActionResult> RenderLifecycle(long id, ProductLifecycleOperation operation, ProductLifecycleCommand? input, CancellationToken ct)
    {
        if (User.DangPhaiDoiMatKhau()) return Forbid();
        try
        {
            var row = await lifecycle.PreviewAsync(id, User.LayMaVaiTro(), ct);
            ViewData["Operation"] = operation;
            ViewData["Command"] = input ?? new() { PhienBan = row.PhienBan };
            return View(ViewRoot + "Lifecycle.cshtml", row);
        }
        catch (LoiNghiepVu ex) when (ex.MaHttp == 404) { return NotFound(ex.Message); }
    }

    // ---------- Hàm dùng chung ----------

    private long ActorId => checked((long)User.LayTaiKhoanId());

    private async Task<CategoryListItemDto[]> AllCategoriesAsync(CancellationToken ct) =>
        (await categories.GetCategoriesAsync(new() { Size = 100 }, ct)).Items.ToArray();

    private async Task<CategoryListItemDto[]> ActiveCategoriesAsync(CancellationToken ct) =>
        (await AllCategoriesAsync(ct)).Where(x => x.TrangThai == "HOAT_DONG").ToArray();

    /// <summary>Đưa lỗi nghiệp vụ vào ModelState để form hiển thị đúng trường.</summary>
    private void AddErrors(LoiNghiepVu ex)
    {
        Response.StatusCode = ex.MaHttp;
        if (ex.ChiTiet is IEnumerable<LoiTruong> errors)
            foreach (var error in errors) ModelState.AddModelError(error.Truong, error.Loi);
        else ModelState.AddModelError(string.Empty, ex.Message);
    }

    private IActionResult ListError(int status, string message)
    {
        Response.StatusCode = status; ViewData["ListError"] = message;
        return View(ViewRoot + "Index.cshtml", new PagedResultDto<ProductListItemDto>([], 0, 1, 20));
    }

    private IActionResult PriceListError(int status, string message)
    {
        Response.StatusCode = status; ViewData["PriceError"] = message;
        return View(ViewRoot + "Prices.cshtml", new PagedResultDto<ProductPriceDto>([], 0, 1, 20));
    }
}
