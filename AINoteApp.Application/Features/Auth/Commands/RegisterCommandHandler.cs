using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;

    public RegisterCommandHandler(IUnitOfWork uow, IPasswordHasher hasher, IJwtService jwt)
    {
        _uow = uow;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponse> Handle(RegisterCommand req, CancellationToken ct)
    {
        var email = req.Email.ToLowerInvariant().Trim();
        if (await _uow.Users.ExistsByEmailAsync(email, ct))
            throw new ConflictException("Email đã tồn tại.");

        var userRole = await _uow.Roles.GetByNameAsync("User", ct);
        var user = new User
        {
            Email = email,
            FullName = req.FullName.Trim(),
            PasswordHash = _hasher.Hash(req.Password),
            Role = UserRole.User,
            RoleId = userRole?.Id,
            PlanType = PlanType.Free
        };

        await _uow.Users.CreateAsync(user, ct);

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
            userRole?.Name ?? user.Role.ToString(),
            user.IsActive,
            user.CreatedAt,
            user.PlanType.ToString(),
            user.UpdatedAt);

        return new AuthResponse(_jwt.GenerateAccessToken(user), refreshToken, dto);
    }
}
