using ExpenseClaims.Application.DTOs.Reports;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IReportService
{
    Task<PayoutSummaryDto> GetPayoutSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
}