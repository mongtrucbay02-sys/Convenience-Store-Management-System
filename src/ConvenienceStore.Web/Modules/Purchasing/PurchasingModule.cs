using ConvenienceStore.Web.Modules.Purchasing.Services;

namespace ConvenienceStore.Web.Modules.Purchasing;

/// <summary>Module Nhập hàng (NH-01 → NH-09): nhà cung cấp, phiếu nhập, lịch sử nhập theo nhà cung cấp.</summary>
public static class PurchasingModule
{
    public static IServiceCollection AddModulePurchasing(this IServiceCollection services)
    {
        services.AddScoped<PurchaseReceiptService>();
        services.AddScoped<SupplierPurchaseHistoryService>();
        return services;
    }
}
