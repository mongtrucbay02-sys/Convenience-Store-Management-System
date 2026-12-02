using ConvenienceStore.Web.Modules.Promotions.Services;

namespace ConvenienceStore.Web.Modules.Promotions;

/// <summary>Module Khuyến mãi (KM-01 → KM-04).</summary>
public static class PromotionsModule
{
    public static IServiceCollection AddModulePromotions(this IServiceCollection services)
    {
        services.AddScoped<IPromotionDataSource, PostgreSqlPromotionDataSource>();
        services.AddScoped<IProductLookup, PostgreSqlProductLookup>();
        services.AddScoped<IPromotionService, PromotionService>();
        services.AddScoped<PromotionUsageStore>();
        return services;
    }
}
