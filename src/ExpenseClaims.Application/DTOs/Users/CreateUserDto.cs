namespace ExpenseClaims.Application.DTOs.Users;

public sealed class CreateUserDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public IReadOnlyCollection<string> Roles { get; set; } = [];
}