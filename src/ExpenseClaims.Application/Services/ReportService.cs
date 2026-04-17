using ExpenseClaims.Application.DTOs.Reports;
using ExpenseClaims.Application.Interfaces.Persistence;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Application.Services;

public sealed class ReportService : IReportService
{
    private readonly IAppDbContext _dbContext;

    public ReportService(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PayoutSummaryDto> GetPayoutSummaryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var normalizedFrom = from.Date;
        var normalizedTo = to.Date.AddDays(1).AddTicks(-1);

        var paidRequests = await _dbContext.ExpenseRequests
            .AsNoTracking()
            .Where(x => x.Status == ExpenseRequestStatus.Paid)
            .Where(x => x.PayoutRecords.Any(p => p.PaidAt >= normalizedFrom && p.PaidAt <= normalizedTo))
            .ToListAsync(cancellationToken);

        return new PayoutSummaryDto
        {
            From = normalizedFrom,
            To = normalizedTo,
            TotalPaidAmount = paidRequests.Sum(x => x.Amount),
            RequestCount = paidRequests.Count
        };
    }
}