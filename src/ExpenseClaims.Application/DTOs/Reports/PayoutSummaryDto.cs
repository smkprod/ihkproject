namespace ExpenseClaims.Application.DTOs.Reports;

public sealed class PayoutSummaryDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalPaidAmount { get; set; }
    public int RequestCount { get; set; }
}