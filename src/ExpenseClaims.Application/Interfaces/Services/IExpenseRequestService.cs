using ExpenseClaims.Application.DTOs.ExpenseRequests;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IExpenseRequestService
{
    Task<IReadOnlyCollection<ExpenseRequestListItemDto>> GetAccessibleRequestsAsync(CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> CreateAsync(CreateExpenseRequestDto request, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> UpdateAsync(Guid id, UpdateExpenseRequestDto request, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> SubmitAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> ApproveAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> RejectAsync(Guid id, RejectExpenseRequestDto request, CancellationToken cancellationToken = default);
    Task<ExpenseRequestDetailsDto> MarkPaidAsync(Guid id, MarkPaidDto request, CancellationToken cancellationToken = default);
}