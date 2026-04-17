namespace ExpenseClaims.Application.DTOs.ExpenseRequests;

public class CreateExpenseRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string? Category { get; set; }
}