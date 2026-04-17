using ExpenseClaims.Application.DTOs.Auth;
using ExpenseClaims.Domain.Entities;

namespace ExpenseClaims.Application.Interfaces.Auth;

public interface ITokenService
{
    Task<LoginResponseDto> CreateTokenAsync(ApplicationUser user, IReadOnlyCollection<string> roles);
}