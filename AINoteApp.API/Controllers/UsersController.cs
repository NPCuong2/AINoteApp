using AINoteApp.API.Authorization;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Features.Users;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public UsersController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
        => Ok(await _mediator.Send(new GetCurrentUserProfileQuery(_currentUser.UserId), ct));

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateUserCommand(_currentUser.UserId, req.FullName, req.AvatarUrl), ct));

    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, CancellationToken ct)
    {
        await _mediator.Send(new ChangePasswordCommand(_currentUser.UserId, req.CurrentPassword, req.NewPassword), ct);
        return NoContent();
    }
}

[Authorize]
[RequirePermission("admin.access")]
[ApiController]
[Route("api/admin/users")]
public class AdminUsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public AdminUsersController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpGet]
    [RequirePermission("users.read")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] string? role,
        [FromQuery] PlanType? plan,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
        => Ok(await _mediator.Send(new GetUsersPagedQuery(search, role, plan, isActive, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    [RequirePermission("users.read")]
    public async Task<IActionResult> GetUser(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetUserByIdQuery(id), ct));

    [HttpPost]
    [RequirePermission("users.create")]
    public async Task<IActionResult> Create([FromBody] AdminCreateUserRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateUserCommand(
            req.Email,
            req.Password,
            req.FullName,
            req.AvatarUrl,
            req.Role,
            req.Plan,
            _currentUser.UserId), ct);

        return CreatedAtAction(nameof(GetUser), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateUserCommand(id, req.FullName, req.AvatarUrl), ct));

    [HttpPut("{id:guid}/status")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUserStatusRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateUserStatusCommand(id, req.IsActive, _currentUser.UserId), ct));

    [HttpPut("{id:guid}/role")]
    [RequirePermission("users.manage_roles")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateUserRoleRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateUserRoleCommand(id, req.Role, _currentUser.UserId), ct));

    [HttpPut("{id:guid}/plan")]
    [RequirePermission("subscriptions.manage")]
    public async Task<IActionResult> UpdatePlan(Guid id, [FromBody] UpdateUserPlanRequest req, CancellationToken ct)
        => Ok(await _mediator.Send(new UpdateUserPlanCommand(id, req.Plan, _currentUser.UserId), ct));

    [HttpPut("{id:guid}/reset-password")]
    [RequirePermission("users.update")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetPasswordRequest req, CancellationToken ct)
    {
        await _mediator.Send(new ResetPasswordCommand(id, req.NewPassword, _currentUser.UserId), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [RequirePermission("users.delete")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DeleteUserCommand(id, _currentUser.UserId), ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/restore")]
    [RequirePermission("users.delete")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new RestoreUserCommand(id, _currentUser.UserId), ct));
}

public record AdminCreateUserRequest(
    string Email,
    string Password,
    string FullName,
    string? AvatarUrl,
    string Role,
    PlanType Plan);
