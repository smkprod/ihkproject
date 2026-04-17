using System.Net;
using ExpenseClaims.Application.DTOs.Auth;
using ExpenseClaims.Application.Exceptions;
using ExpenseClaims.Application.Interfaces.Auth;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpenseClaims.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppException("E-Mail und Passwort sind erforderlich.", (int)HttpStatusCode.BadRequest);
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userManager.FindByEmailAsync(normalizedEmail);

        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
        {
            throw new AppException("Ungueltige E-Mail oder ungueltiges Passwort.", (int)HttpStatusCode.Unauthorized);
        }

        var roles = (await _userManager.GetRolesAsync(user)).ToArray();
        return await _tokenService.CreateTokenAsync(user, roles);
    }
}