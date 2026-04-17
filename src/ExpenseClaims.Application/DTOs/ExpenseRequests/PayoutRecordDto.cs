namespace ExpenseClaims.Application.DTOs.ExpenseRequests;

public sealed class PayoutRecordDto
{
    public Guid Id { get; set; }
    public DateTime PaidAt { get; set; }
    public string PaidByUserId { get; set; } = string.Empty;
    public string PaidByUserName { get; set; } = string.Empty;
    public string? Comment { get; set; }
}