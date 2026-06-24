using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;

    public LoginCommandHandler(IUnitOfWork uow, IPasswordHasher hasher, IJwtService jwt)
    {
        _uow = uow;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> Handle(LoginCommand req, CancellationToken ct)
    {
        var user = await _uow.Users.GetByEmailAsync(req.Email.ToLowerInvariant().Trim(), ct)
            ?? throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");

        if (!_hasher.Verify(req.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Email hoặc mật khẩu không đúng.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Tài khoản đã bị khóa.");

        var refreshToken = _jwt.GenerateRefreshToken(user);
        await _uow.RefreshTokens.CreateAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = TokenHashHelper.Hash(refreshToken),
            ExpiresAt = _jwt.GetRefreshTokenExpiry()
        }, ct);
        await _uow.SaveChangesAsync(ct);

        var dto = new UserDto(
            user.Id,
            user.Email,
            user.FullName,
            user.AvatarUrl,
            user.AssignedRole?.Name ?? user.Role.ToString(),
            user.IsActive,
            user.CreatedAt,
            user.PlanType.ToString(),
            user.UpdatedAt);

        return new AuthResponse(_jwt.GenerateAccessToken(user), refreshToken, dto);
    }
}
