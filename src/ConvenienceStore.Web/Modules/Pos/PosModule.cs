using ConvenienceStore.Web.Modules.Auth.Security;
using ConvenienceStore.Web.Modules.Pos.Services;
using ConvenienceStore.Web.Modules.Reports;

namespace ConvenienceStore.Web.Modules.Pos;

/// <summary>Module Bán hàng (POS-01 → POS-12): giỏ hàng, đơn tạm, thanh toán, hóa đơn, hủy hóa đơn.</summary>
public static class PosModule
{
    /// <remarks>Gọi sau <c>AddModuleAuth()</c> vì module này ghi đè chính sách BAN_HANG và HOA_DON_HUY.</remarks>
    public static IServiceCollection AddModulePos(this IServiceCollection services)
    {
        // Danh mục bán hàng và giỏ hàng (POS-01, POS-02, POS-09)
        services.AddScoped<PostgreSqlPosCatalog>();
        services.AddScoped<PosCartService>();
        services.AddScoped<PosHeldOrderService>();

        // Thanh toán và hoàn tất đơn (POS-05, POS-07)
        services.AddScoped<PosPaymentService>();
        services.AddScoped<PosCheckoutService>();
        services.AddScoped<IPosCheckoutStore, PostgreSqlPosCheckoutStore>();

        // Hóa đơn: xem, in, tra cứu, hủy (POS-07, POS-10, POS-11, POS-12)
        services.AddScoped<PosInvoiceService>();
        services.AddScoped<IPosInvoiceStore, PostgreSqlPosInvoiceStore>();
        services.AddScoped<PosInvoiceListService>();
        services.AddScoped<IPosInvoiceListStore, PostgreSqlPosInvoiceListStore>();
        services.AddScoped<PosInvoiceCancellationService>();

        services.AddAuthorization(options =>
        {
            // Bán hàng: Admin hoặc tài khoản có quyền BAN_HANG
            options.AddPolicy(MaQuyen.BanHang, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context =>
                    context.User.IsInRole(AuthorizationPolicies.AdminRole)
                    || context.User.HasClaim(ThongTinXacThuc.ClaimQuyen, MaQuyen.BanHang)));

            // Xem hóa đơn (POS-10, POS-11)
            options.AddPolicy(PosInvoiceAccess.PolicyXem, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context => PosInvoiceAccess.CoQuyenXem(context.User)));

            // Chỉ Admin được hủy hóa đơn đã thanh toán (POS-12)
            options.AddPolicy(MaQuyen.HoaDonHuy, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(AuthorizationPolicies.AdminRole));
        });

        return services;
    }
}
