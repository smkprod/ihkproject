using System.Net;
using ExpenseClaims.Application.DTOs.Users;
using ExpenseClaims.Application.Exceptions;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Entities;
using ExpenseClaims.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseClaims.Application.Services;

public sealed class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<UserListItemDto> CreateUserAsync(CreateUserDto request, CancellationToken cancellationToken = default)
    {
        ValidateRoles(request.Roles);

        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AppException("Vollstaendiger Name, E-Mail und Passwort sind erforderlich.", (int)HttpStatusCode.BadRequest);
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
        {
            throw new AppException("Es existiert bereits ein Benutzer mit dieser E-Mail-Adresse.", (int)HttpStatusCode.Conflict);
        }

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = request.FullName.Trim(),
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            throw new AppException(string.Join(" ", createResult.Errors.Select(x => x.Description)), (int)HttpStatusCode.BadRequest);
        }

        if (request.Roles.Count > 0)
        {
            var roleResult = await _userManager.AddToRolesAsync(user, request.Roles);
            if (!roleResult.Succeeded)
            {
                throw new AppException(string.Join(" ", roleResult.Errors.Select(x => x.Description)), (int)HttpStatusCode.BadRequest);
            }
        }

        return await MapUserAsync(user);
    }

    public async Task<IReadOnlyCollection<UserListItemDto>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userManager.Users.OrderBy(x => x.FullName).ToListAsync(cancellationToken);
        var result = new List<UserListItemDto>(users.Count);

        foreach (var user in users)
        {
            result.Add(await MapUserAsync(user));
        }

        return result;
    }

    public async Task<UserListItemDto> UpdateRolesAsync(string userId, UpdateUserRolesDto request, CancellationToken cancellationToken = default)
    {
        ValidateRoles(request.Roles);

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            throw new AppException("Benutzer wurde nicht gefunden.", (int)HttpStatusCode.NotFound);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        var toRemove = currentRoles.Except(request.Roles).ToArray();
        var toAdd = request.Roles.Except(currentRoles).ToArray();

        if (toRemove.Length > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, toRemove);
            if (!removeResult.Succeeded)
            {
                throw new AppException(string.Join(" ", removeResult.Errors.Select(x => x.Description)), (int)HttpStatusCode.BadRequest);
            }
        }

        if (toAdd.Length > 0)
        {
            var addResult = await _userManager.AddToRolesAsync(user, toAdd);
            if (!addResult.Succeeded)
            {
                throw new AppException(string.Join(" ", addResult.Errors.Select(x => x.Description)), (int)HttpStatusCode.BadRequest);
            }
        }

        return await MapUserAsync(user);
    }

    private static void ValidateRoles(IReadOnlyCollection<string> roles)
    {
        var invalidRoles = roles.Where(role => !SystemRoles.All.Contains(role)).ToArray();
        if (invalidRoles.Length > 0)
        {
            throw new AppException($"Ungueltige Rollen: {string.Join(", ", invalidRoles)}", (int)HttpStatusCode.BadRequest);
        }
    }

    private async Task<UserListItemDto> MapUserAsync(ApplicationUser user)
    {
        var roles = (await _userManager.GetRolesAsync(user)).ToArray();
        return new UserListItemDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            Roles = roles
        };
    }
}