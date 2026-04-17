namespace ExpenseClaims.Application.DTOs.Dashboard;

public sealed class DashboardOverviewDto
{
    public int TotalRequests { get; set; }
    public int DraftRequests { get; set; }
    public int WaitingForReviewRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int PaidRequests { get; set; }
    public decimal TotalPaidAmount { get; set; }
}