using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Auth.Commands;

public record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResponse>;