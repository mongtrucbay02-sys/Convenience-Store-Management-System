using ConvenienceStore.Web.Data;
using ConvenienceStore.Web.Modules.Auth;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Modules.Customers;
using ConvenienceStore.Web.Modules.Inventory;
using ConvenienceStore.Web.Modules.Pos;
using ConvenienceStore.Web.Modules.Products;
using ConvenienceStore.Web.Modules.Promotions;
using ConvenienceStore.Web.Modules.Purchasing;
using ConvenienceStore.Web.Modules.Reports;
using ConvenienceStore.Web.Modules.Returns;
using ConvenienceStore.Web.Shared.Errors;

// SmartMart – Hệ thống quản lý cửa hàng tiện lợi.
// Kiến trúc: Modular Monolith (ASP.NET Core MVC + Web API), mỗi module tự đăng ký service trong <Module>Module.cs.

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. MVC, WEB API, HẠ TẦNG DÙNG CHUNG
// ==========================================

builder.Services.AddControllersWithViews().AddRazorOptions(options =>
    options.AreaViewLocationFormats.Insert(0, "/Modules/{2}/Views/{1}/{0}.cshtml"));
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddXuLyLoiApi();

// ==========================================
// 2. KẾT NỐI CSDL (PostgreSQL / Supabase)
// ==========================================

// Đọc .env / biến môi trường, chuẩn hóa chuỗi kết nối và đăng ký DbContext (Data/KetNoiCsdl.cs).
builder.AddCuaHangDatabase();

// ==========================================
// 3. CÁC MODULE NGHIỆP VỤ
// ==========================================
// Auth phải đăng ký trước: các module sau có thể ghi đè chính sách phân quyền mặc định.

builder.Services
    .AddModuleAuth()          // AUTH: đăng nhập, phiên, tài khoản, vai trò
    .AddModuleProducts()      // SP: sản phẩm, danh mục, giá
    .AddModulePurchasing()    // NH: nhà cung cấp, phiếu nhập
    .AddModuleInventory()     // KHO: tồn kho, kiểm kê, xuất hủy
    .AddModulePos()           // POS: bán hàng, hóa đơn
    .AddModuleReturns()       // DT: đổi trả, hoàn tiền, quỹ tiền mặt
    .AddModuleCustomers()     // KH: khách hàng, tích điểm
    .AddModulePromotions()    // KM: khuyến mãi
    .AddModuleReports();      // BC: báo cáo, tổng quan

// ==========================================
// 4. KHỞI TẠO ADMIN
// ==========================================

builder.Services.Configure<AdminDauTienOptions>(
    builder.Configuration.GetSection(
        AdminDauTienOptions.TenMuc));

builder.Services.AddScoped<KhoiTaoAdminDauTien>();

// ==========================================
// 5. BUILD APPLICATION
// ==========================================

var app = builder.Build();

await KhoiTaoAdminDauTien.ChayKhiKhoiDongAsync(
    app.Services);

// ==========================================
// 6. HTTP PIPELINE
// ==========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseXuLyLoiApi();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ==========================================
// 7. ROUTING
// ==========================================

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();

// ==========================================
// 8. RUN
// ==========================================

app.Run();
