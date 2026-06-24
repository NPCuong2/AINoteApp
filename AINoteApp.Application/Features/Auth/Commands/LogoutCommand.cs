using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public record LogoutCommand(Guid UserId, string RefreshToken) : IRequest;
public record RevokeRefreshTokenCommand(string RefreshToken) : IRequest;
public record RevokeAllRefreshTokensCommand(Guid UserId) : IRequest;
