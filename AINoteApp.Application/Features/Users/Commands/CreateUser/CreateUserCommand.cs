using AINoteApp.Application.DTOs;
using MediatR;

namespace AINoteApp.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Email,
    string Password,
    string FullName
) : IRequest<UserDto>;
