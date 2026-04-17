using ExpenseClaims.Application.DTOs.Dashboard;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default);
}