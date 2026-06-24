using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDto>>
{
    private readonly IUnitOfWork _uow;
    public GetAllUsersQueryHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<UserDto>> Handle(
        GetAllUsersQuery request, CancellationToken ct)
    {
        var users = await _uow.Users.GetAllAsync(ct);
        return users.Select(u => new UserDto(u.Id, u.Email,
            u.FullName, u.AvatarUrl, u.Role.ToString(),
            u.IsActive, u.CreatedAt));
    }
}
