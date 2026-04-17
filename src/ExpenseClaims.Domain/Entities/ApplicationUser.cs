using Microsoft.AspNetCore.Identity;

namespace ExpenseClaims.Domain.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public ICollection<ExpenseRequest> ExpenseRequests { get; set; } = [];
    public ICollection<ExpenseRequest> ReviewedRequests { get; set; } = [];
    public ICollection<PayoutRecord> ProcessedPayouts { get; set; } = [];
}