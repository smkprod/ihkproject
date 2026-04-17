using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseClaims.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IExpenseRequestService, ExpenseRequestService>();
        services.AddScoped<IReceiptService, ReceiptService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }
}