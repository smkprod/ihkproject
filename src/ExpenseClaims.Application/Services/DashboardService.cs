using System.Net;
using ExpenseClaims.Application.DTOs.Dashboard;
using ExpenseClaims.Application.Exceptions;
using ExpenseClaims.Application.Interfaces.Auth;
using ExpenseClaims.Application.Interfaces.Persistence;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Application.Services;

public sealed class DashboardService : IDashboardService
{
    private readonly IAppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public DashboardService(IAppDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<DashboardOverviewDto> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.UserId))
        {
            throw new AppException("Authentifizierung ist erforderlich.", (int)HttpStatusCode.Unauthorized);
        }

        var query = _dbContext.ExpenseRequests.AsNoTracking().AsQueryable();

        if (_currentUserService.IsInRole(SystemRoles.Employee))
        {
            query = query.Where(x => x.EmployeeId == _currentUserService.UserId);
        }
        else if (_currentUserService.IsInRole(SystemRoles.Reviewer))
        {
            query = query.Where(x => x.Status == ExpenseRequestStatus.WaitingForReview || x.ReviewerId == _currentUserService.UserId);
        }
        else if (_currentUserService.IsInRole(SystemRoles.Accounting))
        {
            query = query.Where(x => x.Status == ExpenseRequestStatus.Approved || x.Status == ExpenseRequestStatus.Paid);
        }

        var requests = await query.ToListAsync(cancellationToken);

        return new DashboardOverviewDto
        {
            TotalRequests = requests.Count,
            DraftRequests = requests.Count(x => x.Status == ExpenseRequestStatus.Draft),
            WaitingForReviewRequests = requests.Count(x => x.Status == ExpenseRequestStatus.WaitingForReview),
            ApprovedRequests = requests.Count(x => x.Status == ExpenseRequestStatus.Approved),
            RejectedRequests = requests.Count(x => x.Status == ExpenseRequestStatus.Rejected),
            PaidRequests = requests.Count(x => x.Status == ExpenseRequestStatus.Paid),
            TotalPaidAmount = requests.Where(x => x.Status == ExpenseRequestStatus.Paid).Sum(x => x.Amount)
        };
    }
}