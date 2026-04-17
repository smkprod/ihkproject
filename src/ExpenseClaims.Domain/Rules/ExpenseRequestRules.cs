using ExpenseClaims.Domain.Enums;

namespace ExpenseClaims.Domain.Rules;

public static class ExpenseRequestRules
{
    public static bool CanEdit(ExpenseRequestStatus status) =>
        status is ExpenseRequestStatus.Draft or ExpenseRequestStatus.Rejected;

    public static bool CanSubmit(ExpenseRequestStatus status) =>
        status is ExpenseRequestStatus.Draft or ExpenseRequestStatus.Rejected;

    public static bool CanApprove(ExpenseRequestStatus status) =>
        status == ExpenseRequestStatus.WaitingForReview;

    public static bool CanReject(ExpenseRequestStatus status) =>
        status == ExpenseRequestStatus.WaitingForReview;

    public static bool CanMarkAsPaid(ExpenseRequestStatus status) =>
        status == ExpenseRequestStatus.Approved;
}