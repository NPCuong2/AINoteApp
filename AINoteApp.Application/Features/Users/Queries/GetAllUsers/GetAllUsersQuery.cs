using AINoteApp.Application.DTOs;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Users.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<IEnumerable<UserDto>>;