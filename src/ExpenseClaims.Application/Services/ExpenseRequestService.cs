using System.Net;
using ExpenseClaims.Application.DTOs.ExpenseRequests;
using ExpenseClaims.Application.Exceptions;
using ExpenseClaims.Application.Interfaces.Auth;
using ExpenseClaims.Application.Interfaces.Persistence;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Entities;
using ExpenseClaims.Domain.Enums;
using ExpenseClaims.Domain.Rules;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Application.Services;

public sealed class ExpenseRequestService : IExpenseRequestService
{
    private readonly IAppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public ExpenseRequestService(IAppDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyCollection<ExpenseRequestListItemDto>> GetAccessibleRequestsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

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

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new ExpenseRequestListItemDto
            {
                Id = x.Id,
                Title = x.Title,
                ExpenseDate = x.ExpenseDate,
                Amount = x.Amount,
                Currency = x.Currency,
                Category = x.Category,
                Status = x.Status,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ExpenseRequestDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var entity = await LoadExpenseRequestAsync(id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        EnsureCanAccess(entity);
        return Map(entity);
    }

    public async Task<ExpenseRequestDetailsDto> CreateAsync(CreateExpenseRequestDto request, CancellationToken cancellationToken = default)
    {
        EnsureEmployee();
        ValidateRequest(request);

        var entity = new ExpenseRequest
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            ExpenseDate = request.ExpenseDate,
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category.Trim(),
            Status = ExpenseRequestStatus.Draft,
            EmployeeId = _currentUserService.UserId!
        };

        _dbContext.ExpenseRequests.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var reloaded = await LoadExpenseRequestAsync(entity.Id, cancellationToken) ?? entity;
        return Map(reloaded);
    }

    public async Task<ExpenseRequestDetailsDto> UpdateAsync(Guid id, UpdateExpenseRequestDto request, CancellationToken cancellationToken = default)
    {
        EnsureEmployee();
        ValidateRequest(request);

        var entity = await LoadExpenseRequestAsync(id, cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        EnsureOwner(entity);

        if (!ExpenseRequestRules.CanEdit(entity.Status))
        {
            throw new AppException("Nur Entwuerfe oder abgelehnte Antraege koennen bearbeitet werden.", (int)HttpStatusCode.BadRequest);
        }

        entity.Title = request.Title.Trim();
        entity.Description = request.Description.Trim();
        entity.ExpenseDate = request.ExpenseDate;
        entity.Amount = request.Amount;
        entity.Currency = request.Currency.Trim().ToUpperInvariant();
        entity.Category = string.IsNullOrWhiteSpace(request.Category) ? null : request.Category.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<ExpenseRequestDetailsDto> SubmitAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureEmployee();

        var entity = await LoadExpenseRequestAsync(id, cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        EnsureOwner(entity);

        if (!ExpenseRequestRules.CanSubmit(entity.Status))
        {
            throw new AppException("Nur Entwuerfe oder abgelehnte Antraege koennen eingereicht werden.", (int)HttpStatusCode.BadRequest);
        }

        if (entity.Receipt is null)
        {
            throw new AppException("Vor dem Einreichen muss ein Beleg hochgeladen werden.", (int)HttpStatusCode.BadRequest);
        }

        entity.Status = ExpenseRequestStatus.WaitingForReview;
        entity.RejectionReason = null;
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<ExpenseRequestDetailsDto> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureReviewer();

        var entity = await LoadExpenseRequestAsync(id, cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        if (!ExpenseRequestRules.CanApprove(entity.Status))
        {
            throw new AppException("Nur Antraege im Pruefstatus koennen genehmigt werden.", (int)HttpStatusCode.BadRequest);
        }

        entity.Status = ExpenseRequestStatus.Approved;
        entity.ReviewerId = _currentUserService.UserId;
        entity.RejectionReason = null;
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<ExpenseRequestDetailsDto> RejectAsync(Guid id, RejectExpenseRequestDto request, CancellationToken cancellationToken = default)
    {
        EnsureReviewer();

        var entity = await LoadExpenseRequestAsync(id, cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        if (!ExpenseRequestRules.CanReject(entity.Status))
        {
            throw new AppException("Nur Antraege im Pruefstatus koennen abgelehnt werden.", (int)HttpStatusCode.BadRequest);
        }

        entity.Status = ExpenseRequestStatus.Rejected;
        entity.ReviewerId = _currentUserService.UserId;
        entity.RejectionReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        entity.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<ExpenseRequestDetailsDto> MarkPaidAsync(Guid id, MarkPaidDto request, CancellationToken cancellationToken = default)
    {
        EnsureAccounting();

        var currentStatus = await _dbContext.ExpenseRequests
            .Where(x => x.Id == id)
            .Select(x => new { x.Id, x.Status })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new AppException("Antrag wurde nicht gefunden.", (int)HttpStatusCode.NotFound);

        if (!ExpenseRequestRules.CanMarkAsPaid(currentStatus.Status))
        {
            throw new AppException("Nur genehmigte Antraege koennen als ausgezahlt markiert werden.", (int)HttpStatusCode.BadRequest);
        }

        var utcNow = DateTime.UtcNow;
        var affectedRows = await _dbContext.ExpenseRequests
            .Where(x => x.Id == id && x.Status == ExpenseRequestStatus.Approved)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Status, ExpenseRequestStatus.Paid)
                .SetProperty(x => x.UpdatedAt, utcNow), cancellationToken);

        if (affectedRows == 0)
        {
            throw new AppException("Der Antrag konnte nicht als ausgezahlt markiert werden, weil er zwischenzeitlich geaendert wurde.", (int)HttpStatusCode.Conflict);
        }

        _dbContext.PayoutRecords.Add(new PayoutRecord
        {
            ExpenseRequestId = id,
            PaidAt = utcNow,
            PaidByUserId = _currentUserService.UserId!,
            Comment = string.IsNullOrWhiteSpace(request.Comment) ? null : request.Comment.Trim()
        });

        await _dbContext.SaveChangesAsync(cancellationToken);

        var entity = await LoadExpenseRequestAsync(id, cancellationToken)
            ?? throw new AppException("Der Antrag wurde nach der Aktualisierung nicht mehr gefunden.", (int)HttpStatusCode.NotFound);

        return Map(entity);
    }

    private async Task<ExpenseRequest?> LoadExpenseRequestAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.ExpenseRequests
            .Include(x => x.Employee)
            .Include(x => x.Reviewer)
            .Include(x => x.Receipt)
            .Include(x => x.PayoutRecords)
                .ThenInclude(x => x.PaidByUser)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    private void EnsureCanAccess(ExpenseRequest entity)
    {
        if (_currentUserService.IsInRole(SystemRoles.Administrator))
        {
            return;
        }

        if (_currentUserService.IsInRole(SystemRoles.Employee) && entity.EmployeeId == _currentUserService.UserId)
        {
            return;
        }

        if (_currentUserService.IsInRole(SystemRoles.Reviewer) && entity.Status != ExpenseRequestStatus.Draft)
        {
            return;
        }

        if (_currentUserService.IsInRole(SystemRoles.Accounting) && entity.Status is ExpenseRequestStatus.Approved or ExpenseRequestStatus.Paid)
        {
            return;
        }

        throw new AppException("Sie duerfen diesen Antrag nicht aufrufen.", (int)HttpStatusCode.Forbidden);
    }

    private void EnsureOwner(ExpenseRequest entity)
    {
        if (entity.EmployeeId != _currentUserService.UserId)
        {
            throw new AppException("Sie duerfen diesen Antrag nicht bearbeiten.", (int)HttpStatusCode.Forbidden);
        }
    }

    private void EnsureAuthenticated()
    {
        if (!_currentUserService.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUserService.UserId))
        {
            throw new AppException("Authentifizierung ist erforderlich.", (int)HttpStatusCode.Unauthorized);
        }
    }

    private void EnsureEmployee()
    {
        EnsureAuthenticated();
        if (!_currentUserService.IsInRole(SystemRoles.Employee))
        {
            throw new AppException("Die Rolle Mitarbeiter ist erforderlich.", (int)HttpStatusCode.Forbidden);
        }
    }

    private void EnsureReviewer()
    {
        EnsureAuthenticated();
        if (!_currentUserService.IsInRole(SystemRoles.Reviewer))
        {
            throw new AppException("Die Rolle Pruefer ist erforderlich.", (int)HttpStatusCode.Forbidden);
        }
    }

    private void EnsureAccounting()
    {
        EnsureAuthenticated();
        if (!_currentUserService.IsInRole(SystemRoles.Accounting))
        {
            throw new AppException("Die Rolle Buchhaltung ist erforderlich.", (int)HttpStatusCode.Forbidden);
        }
    }

    private static void ValidateRequest(CreateExpenseRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
        {
            throw new AppException("Titel und Beschreibung sind erforderlich.", (int)HttpStatusCode.BadRequest);
        }

        if (request.Amount <= 0)
        {
            throw new AppException("Der Betrag muss groesser als 0 sein.", (int)HttpStatusCode.BadRequest);
        }

        if (request.ExpenseDate == default)
        {
            throw new AppException("Das Ausgabedatum ist erforderlich.", (int)HttpStatusCode.BadRequest);
        }

        if (string.IsNullOrWhiteSpace(request.Currency))
        {
            throw new AppException("Die Waehrung ist erforderlich.", (int)HttpStatusCode.BadRequest);
        }
    }

    private static ExpenseRequestDetailsDto Map(ExpenseRequest entity)
    {
        return new ExpenseRequestDetailsDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            ExpenseDate = entity.ExpenseDate,
            Amount = entity.Amount,
            Currency = entity.Currency,
            Category = entity.Category,
            Status = entity.Status,
            EmployeeId = entity.EmployeeId,
            EmployeeName = entity.Employee?.FullName ?? string.Empty,
            ReviewerId = entity.ReviewerId,
            ReviewerName = entity.Reviewer?.FullName,
            RejectionReason = entity.RejectionReason,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
            Receipt = entity.Receipt is null
                ? null
                : new ReceiptDto
                {
                    Id = entity.Receipt.Id,
                    FileName = entity.Receipt.FileName,
                    ContentType = entity.Receipt.ContentType,
                    FileSize = entity.Receipt.FileSize,
                    UploadDate = entity.Receipt.UploadDate
                },
            PayoutHistory = entity.PayoutRecords
                .OrderByDescending(x => x.PaidAt)
                .Select(x => new PayoutRecordDto
                {
                    Id = x.Id,
                    PaidAt = x.PaidAt,
                    PaidByUserId = x.PaidByUserId,
                    PaidByUserName = x.PaidByUser?.FullName ?? string.Empty,
                    Comment = x.Comment
                })
                .ToArray()
        };
    }
}