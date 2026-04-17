using ExpenseClaims.Domain.Enums;

namespace ExpenseClaims.Application.DTOs.ExpenseRequests;

public sealed class ExpenseRequestDetailsDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Category { get; set; }
    public ExpenseRequestStatus Status { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? ReviewerId { get; set; }
    public string? ReviewerName { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ReceiptDto? Receipt { get; set; }
    public IReadOnlyCollection<PayoutRecordDto> PayoutHistory { get; set; } = [];
}