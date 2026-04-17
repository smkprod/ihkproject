namespace ExpenseClaims.Application.DTOs.Users;

public sealed class UpdateUserRolesDto
{
    public IReadOnlyCollection<string> Roles { get; set; } = [];
}