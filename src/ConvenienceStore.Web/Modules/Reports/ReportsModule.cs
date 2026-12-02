using ConvenienceStore.Web.Modules.Reports.Services;

namespace ConvenienceStore.Web.Modules.Reports;

/// <summary>Module Báo cáo (BC-01 → BC-11): tổng quan, báo cáo vận hành, báo cáo khách hàng/đổi trả/khuyến mãi, xuất Excel.</summary>
public static class ReportsModule
{
    public static IServiceCollection AddModuleReports(this IServiceCollection services)
    {
        services.AddScoped<ReportFilterService>();

        // BC-01: tổng quan
        services.AddScoped<IDashboardDataSource, PostgreSqlDashboardDataSource>();
        services.AddScoped<IDashboardService, DashboardService>();

        // BC-02 → BC-08: báo cáo vận hành
        services.AddScoped<IOperationalReportDataSource, PostgreSqlTransactionalReportsDataSource>();
        services.AddScoped<ITransactionalReportsDataSource, PostgreSqlTransactionalReportsDataSource>();
        services.AddScoped<IOperationalReportsService, OperationalReportsService>();

        // BC-09 → BC-11: đổi trả, khách hàng, khuyến mãi
        services.AddScoped<ICustomerReportDataSource, PostgreSqlCustomerReportDataSource>();
        services.AddScoped<CustomerReportsService>();

        services.AddAuthorization(options => options.AddPolicy(
            AuthorizationPolicies.AdminOnly,
            policy => policy.RequireAuthenticatedUser().RequireRole(AuthorizationPolicies.AdminRole)));

        return services;
    }
}
