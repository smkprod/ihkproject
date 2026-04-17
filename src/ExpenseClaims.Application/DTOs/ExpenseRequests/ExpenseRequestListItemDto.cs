using ExpenseClaims.Domain.Enums;

namespace ExpenseClaims.Application.DTOs.ExpenseRequests;

public sealed class ExpenseRequestListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? Category { get; set; }
    public ExpenseRequestStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}