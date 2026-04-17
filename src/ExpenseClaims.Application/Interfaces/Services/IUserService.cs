using ExpenseClaims.Application.DTOs.Users;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IUserService
{
    Task<IReadOnlyCollection<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<UserListItemDto> CreateUserAsync(CreateUserDto request, CancellationToken cancellationToken = default);
    Task<UserListItemDto> UpdateRolesAsync(string userId, UpdateUserRolesDto request, CancellationToken cancellationToken = default);
}