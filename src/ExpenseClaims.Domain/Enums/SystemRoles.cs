namespace ExpenseClaims.Domain.Enums;

public static class SystemRoles
{
    public const string Administrator = "Administrator";
    public const string Employee = "Employee";
    public const string Reviewer = "Reviewer";
    public const string Accounting = "Accounting";

    public static readonly string[] All =
    [
        Administrator,
        Employee,
        Reviewer,
        Accounting
    ];
}