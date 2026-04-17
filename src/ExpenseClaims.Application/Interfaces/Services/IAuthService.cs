using ExpenseClaims.Application.DTOs.Auth;

namespace ExpenseClaims.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}