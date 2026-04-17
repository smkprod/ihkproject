namespace ExpenseClaims.Domain.Enums;

public enum ExpenseRequestStatus
{
    Draft = 1,
    Submitted = 2,
    WaitingForReview = 3,
    Approved = 4,
    Rejected = 5,
    Paid = 6
}