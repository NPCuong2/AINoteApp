using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IUnitOfWork _uow;
    private readonly IJwtService _jwt;

    public RefreshTokenCommandHandler(IUnitOfWork uow, IJwtService jwt)
    {
        _uow = uow;
        _jwt = jwt;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var userId = _jwt.ValidateRefreshToken(request.RefreshToken)
            ?? throw new UnauthorizedAccessException("Refresh token không hợp lệ.");

        var tokenHash = TokenHashHelper.Hash(request.RefreshToken);
        var storedToken = await _uow.RefreshTokens.GetByTokenHashAsync(tokenHash, ct)
            ?? throw new UnauthorizedAccessException("Refresh token không tồn tại.");

        if (storedToken.UserId != userId || !storedToken.IsActive)
            throw new UnauthorizedAccessException("Refresh token đã hết hạn hoặc bị thu hồi.");

        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new UnauthorizedAccessException("Người dùng không tồn tại.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Tài khoản đã bị khóa.");

        var newRefreshToken = _jwt.GenerateRefreshToken(user);
        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.ReplacedByTokenHash = TokenHashHelper.Hash(newRefreshToken);
        await _uow.RefreshTokens.UpdateAsync(storedToken, ct);
        await _uow.RefreshTokens.CreateAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = TokenHashHelper.Hash(newRefreshToken),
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

        return new AuthResponse(_jwt.GenerateAccessToken(user), newRefreshToken, dto);
    }
}
