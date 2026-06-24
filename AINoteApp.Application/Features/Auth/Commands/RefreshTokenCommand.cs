using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;
