using AINoteApp.API.Authorization;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Features.Auth.Commands;
using AINoteApp.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;

    public AuthController(IMediator mediator, ICurrentUserService currentUser)
    {
        _mediator = mediator;
        _currentUser = currentUser;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new RegisterCommand(req.Email, req.Password, req.FullName), ct);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(req.Email, req.Password), ct);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(req.RefreshToken), ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest req, CancellationToken ct)
    {
        await _mediator.Send(new LogoutCommand(_currentUser.UserId, req.RefreshToken), ct);
        return NoContent();
    }

    [Authorize]
    [RequirePermission("admin.access")]
    [HttpPost("revoke")]
    public async Task<IActionResult> RevokeRefreshToken([FromBody] RevokeRefreshTokenRequest req, CancellationToken ct)
    {
        await _mediator.Send(new RevokeRefreshTokenCommand(req.RefreshToken), ct);
        return NoContent();
    }

    [Authorize]
    [RequirePermission("admin.access")]
    [HttpPost("users/{userId:guid}/revoke-all")]
    public async Task<IActionResult> RevokeAllRefreshTokens(Guid userId, CancellationToken ct)
    {
        await _mediator.Send(new RevokeAllRefreshTokensCommand(userId), ct);
        return NoContent();
    }
}
