using ExpenseClaims.Domain.Common;

namespace ExpenseClaims.Domain.Entities;

public sealed class PayoutRecord : BaseEntity
{
    public Guid ExpenseRequestId { get; set; }
    public DateTime PaidAt { get; set; }
    public string PaidByUserId { get; set; } = string.Empty;
    public string? Comment { get; set; }

    public ExpenseRequest? ExpenseRequest { get; set; }
    public ApplicationUser? PaidByUser { get; set; }
}