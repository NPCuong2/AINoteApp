using AINoteApp.Application.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public class LogoutCommandHandler :
    IRequestHandler<LogoutCommand>,
    IRequestHandler<RevokeRefreshTokenCommand>,
    IRequestHandler<RevokeAllRefreshTokensCommand>
{
    private readonly IUnitOfWork _uow;

    public LogoutCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(LogoutCommand request, CancellationToken ct)
    {
        var token = await GetActiveTokenAsync(request.RefreshToken, ct);
        if (token.UserId != request.UserId)
            throw new UnauthorizedAccessException("Refresh token không thuộc người dùng hiện tại.");

        token.RevokedAt = DateTime.UtcNow;
        await _uow.RefreshTokens.UpdateAsync(token, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task Handle(RevokeRefreshTokenCommand request, CancellationToken ct)
    {
        var token = await GetActiveTokenAsync(request.RefreshToken, ct);
        token.RevokedAt = DateTime.UtcNow;
        await _uow.RefreshTokens.UpdateAsync(token, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task Handle(RevokeAllRefreshTokensCommand request, CancellationToken ct)
    {
        var tokens = await _uow.RefreshTokens.ListAsync(ct);
        foreach (var token in tokens.Where(x => x.UserId == request.UserId && x.IsActive))
        {
            token.RevokedAt = DateTime.UtcNow;
            await _uow.RefreshTokens.UpdateAsync(token, ct);
        }

        await _uow.SaveChangesAsync(ct);
    }

    private async Task<AINoteApp.Domain.Entities.RefreshToken> GetActiveTokenAsync(string refreshToken, CancellationToken ct)
    {
        var tokenHash = TokenHashHelper.Hash(refreshToken);
        var token = await _uow.RefreshTokens.GetByTokenHashAsync(tokenHash, ct)
            ?? throw new UnauthorizedAccessException("Refresh token không tồn tại.");

        if (!token.IsActive)
            throw new UnauthorizedAccessException("Refresh token đã hết hạn hoặc bị thu hồi.");

        return token;
    }
}
