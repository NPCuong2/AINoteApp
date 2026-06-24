using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;