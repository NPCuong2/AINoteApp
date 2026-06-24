using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;   // ← đổi using này
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Interfaces;
using MediatR;

namespace AINoteApp.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;

    public CreateUserCommandHandler(IUnitOfWork uow, IPasswordHasher hasher)
    {
        _uow = uow;
        _hasher = hasher;
    }

    public async Task<UserDto> Handle(
        CreateUserCommand request, CancellationToken ct)
    {
        var emailExists = await _uow.Users
            .ExistsByEmailAsync(request.Email, ct);
        if (emailExists)
            throw new Exception("Email đã tồn tại trong hệ thống.");

        var user = new User
        {
            Email = request.Email.ToLower().Trim(),
            FullName = request.FullName.Trim(),
            PasswordHash = _hasher.Hash(request.Password),  // ← dùng interface
        };

        await _uow.Users.CreateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return new UserDto(user.Id, user.Email, user.FullName,
            user.AvatarUrl, user.Role.ToString(),
            user.IsActive, user.CreatedAt);
    }
}