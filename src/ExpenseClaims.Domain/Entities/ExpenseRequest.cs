using ExpenseClaims.Domain.Common;
using ExpenseClaims.Domain.Enums;

namespace ExpenseClaims.Domain.Entities;

public sealed class ExpenseRequest : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string? Category { get; set; }
    public ExpenseRequestStatus Status { get; set; } = ExpenseRequestStatus.Draft;
    public string EmployeeId { get; set; } = string.Empty;
    public string? ReviewerId { get; set; }
    public string? RejectionReason { get; set; }

    public ApplicationUser? Employee { get; set; }
    public ApplicationUser? Reviewer { get; set; }
    public Receipt? Receipt { get; set; }
    public ICollection<PayoutRecord> PayoutRecords { get; set; } = [];
}