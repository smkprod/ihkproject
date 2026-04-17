using ExpenseClaims.Application.DTOs.Users;
using ExpenseClaims.Application.Interfaces.Services;
using ExpenseClaims.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseClaims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = SystemRoles.Administrator)]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<UserListItemDto>>> GetUsers(CancellationToken cancellationToken)
    {
        var users = await _userService.GetUsersAsync(cancellationToken);
        return Ok(users);
    }

    [HttpPost]
    public async Task<ActionResult<UserListItemDto>> CreateUser([FromBody] CreateUserDto request, CancellationToken cancellationToken)
    {
        var user = await _userService.CreateUserAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetUsers), new { id = user.Id }, user);
    }

    [HttpPut("{id}/roles")]
    public async Task<ActionResult<UserListItemDto>> UpdateRoles(string id, [FromBody] UpdateUserRolesDto request, CancellationToken cancellationToken)
    {
        var user = await _userService.UpdateRolesAsync(id, request, cancellationToken);
        return Ok(user);
    }
}