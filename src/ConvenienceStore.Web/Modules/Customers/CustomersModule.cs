using ConvenienceStore.Web.Modules.Customers.Services;

namespace ConvenienceStore.Web.Modules.Customers;

/// <summary>Module Khách hàng thành viên và tích điểm (KH-01 → KH-08).</summary>
public static class CustomersModule
{
    public static IServiceCollection AddModuleCustomers(this IServiceCollection services)
    {
        services.AddScoped<CustomerService>();
        return services;
    }
}
