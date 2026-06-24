using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.NotebookLm;

public record GetRolesQuery() : IRequest<IReadOnlyList<RoleDto>>;
public record GetRoleQuery(Guid Id) : IRequest<RoleDto>;
public record CreateRoleCommand(string Name, string? Description, bool IsSystem) : IRequest<RoleDto>;
public record UpdateRoleCommand(Guid Id, string Name, string? Description, bool IsSystem) : IRequest<RoleDto>;
public record DeleteRoleCommand(Guid Id) : IRequest;

public record GetPermissionsQuery() : IRequest<IReadOnlyList<PermissionDto>>;
public record GetPermissionQuery(Guid Id) : IRequest<PermissionDto>;
public record CreatePermissionCommand(string Name, string Resource, string Action, string? Description) : IRequest<PermissionDto>;
public record UpdatePermissionCommand(Guid Id, string Name, string Resource, string Action, string? Description) : IRequest<PermissionDto>;
public record DeletePermissionCommand(Guid Id) : IRequest;

public record GetRolePermissionsQuery() : IRequest<IReadOnlyList<RolePermissionDto>>;
public record GetRolePermissionQuery(Guid Id) : IRequest<RolePermissionDto>;
public record CreateRolePermissionCommand(Guid RoleId, Guid PermissionId) : IRequest<RolePermissionDto>;
public record UpdateRolePermissionCommand(Guid Id, Guid RoleId, Guid PermissionId) : IRequest<RolePermissionDto>;
public record DeleteRolePermissionCommand(Guid Id) : IRequest;

public record GetUserPermissionsQuery() : IRequest<IReadOnlyList<UserPermissionDto>>;
public record GetUserPermissionQuery(Guid Id) : IRequest<UserPermissionDto>;
public record CreateUserPermissionCommand(Guid UserId, Guid PermissionId, bool IsGranted) : IRequest<UserPermissionDto>;
public record UpdateUserPermissionCommand(Guid Id, Guid UserId, Guid PermissionId, bool IsGranted) : IRequest<UserPermissionDto>;
public record DeleteUserPermissionCommand(Guid Id) : IRequest;

public record GetRefreshTokensQuery() : IRequest<IReadOnlyList<RefreshTokenDto>>;
public record GetRefreshTokenQuery(Guid Id) : IRequest<RefreshTokenDto>;
public record CreateRefreshTokenCommand(Guid UserId, string TokenHash, DateTime ExpiresAt) : IRequest<RefreshTokenDto>;
public record UpdateRefreshTokenCommand(Guid Id, DateTime ExpiresAt, DateTime? RevokedAt) : IRequest<RefreshTokenDto>;
public record DeleteRefreshTokenCommand(Guid Id) : IRequest;

public class RoleHandlers :
    IRequestHandler<GetRolesQuery, IReadOnlyList<RoleDto>>,
    IRequestHandler<GetRoleQuery, RoleDto>,
    IRequestHandler<CreateRoleCommand, RoleDto>,
    IRequestHandler<UpdateRoleCommand, RoleDto>,
    IRequestHandler<DeleteRoleCommand>
{
    private readonly IRoleRepository _repo;
    private readonly IUnitOfWork _uow;

    public RoleHandlers(IRoleRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<RoleDto>> Handle(GetRolesQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<RoleDto> Handle(GetRoleQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Role", request.Id)).ToDto();
    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken ct)
    {
        var entity = new Role { Name = request.Name.Trim(), Description = request.Description, IsSystem = request.IsSystem };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Role", request.Id);
        entity.Name = request.Name.Trim();
        entity.Description = request.Description;
        entity.IsSystem = request.IsSystem;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteRoleCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}

public class PermissionHandlers :
    IRequestHandler<GetPermissionsQuery, IReadOnlyList<PermissionDto>>,
    IRequestHandler<GetPermissionQuery, PermissionDto>,
    IRequestHandler<CreatePermissionCommand, PermissionDto>,
    IRequestHandler<UpdatePermissionCommand, PermissionDto>,
    IRequestHandler<DeletePermissionCommand>
{
    private readonly IPermissionRepository _repo;
    private readonly IUnitOfWork _uow;

    public PermissionHandlers(IPermissionRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<PermissionDto>> Handle(GetPermissionsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<PermissionDto> Handle(GetPermissionQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Permission", request.Id)).ToDto();
    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken ct)
    {
        var entity = new Permission { Name = request.Name.Trim(), Resource = request.Resource.Trim(), Action = request.Action.Trim(), Description = request.Description };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<PermissionDto> Handle(UpdatePermissionCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("Permission", request.Id);
        entity.Name = request.Name.Trim();
        entity.Resource = request.Resource.Trim();
        entity.Action = request.Action.Trim();
        entity.Description = request.Description;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeletePermissionCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}

public class RolePermissionHandlers :
    IRequestHandler<GetRolePermissionsQuery, IReadOnlyList<RolePermissionDto>>,
    IRequestHandler<GetRolePermissionQuery, RolePermissionDto>,
    IRequestHandler<CreateRolePermissionCommand, RolePermissionDto>,
    IRequestHandler<UpdateRolePermissionCommand, RolePermissionDto>,
    IRequestHandler<DeleteRolePermissionCommand>
{
    private readonly IRolePermissionRepository _repo;
    private readonly IUnitOfWork _uow;

    public RolePermissionHandlers(IRolePermissionRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<RolePermissionDto>> Handle(GetRolePermissionsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<RolePermissionDto> Handle(GetRolePermissionQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("RolePermission", request.Id)).ToDto();
    public async Task<RolePermissionDto> Handle(CreateRolePermissionCommand request, CancellationToken ct)
    {
        var entity = new RolePermission { RoleId = request.RoleId, PermissionId = request.PermissionId };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<RolePermissionDto> Handle(UpdateRolePermissionCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("RolePermission", request.Id);
        entity.RoleId = request.RoleId;
        entity.PermissionId = request.PermissionId;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteRolePermissionCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}

public class UserPermissionHandlers :
    IRequestHandler<GetUserPermissionsQuery, IReadOnlyList<UserPermissionDto>>,
    IRequestHandler<GetUserPermissionQuery, UserPermissionDto>,
    IRequestHandler<CreateUserPermissionCommand, UserPermissionDto>,
    IRequestHandler<UpdateUserPermissionCommand, UserPermissionDto>,
    IRequestHandler<DeleteUserPermissionCommand>
{
    private readonly IUserPermissionRepository _repo;
    private readonly IUnitOfWork _uow;

    public UserPermissionHandlers(IUserPermissionRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<UserPermissionDto>> Handle(GetUserPermissionsQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<UserPermissionDto> Handle(GetUserPermissionQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("UserPermission", request.Id)).ToDto();
    public async Task<UserPermissionDto> Handle(CreateUserPermissionCommand request, CancellationToken ct)
    {
        var entity = new UserPermission { UserId = request.UserId, PermissionId = request.PermissionId, IsGranted = request.IsGranted };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<UserPermissionDto> Handle(UpdateUserPermissionCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("UserPermission", request.Id);
        entity.UserId = request.UserId;
        entity.PermissionId = request.PermissionId;
        entity.IsGranted = request.IsGranted;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteUserPermissionCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}

public class RefreshTokenHandlers :
    IRequestHandler<GetRefreshTokensQuery, IReadOnlyList<RefreshTokenDto>>,
    IRequestHandler<GetRefreshTokenQuery, RefreshTokenDto>,
    IRequestHandler<CreateRefreshTokenCommand, RefreshTokenDto>,
    IRequestHandler<UpdateRefreshTokenCommand, RefreshTokenDto>,
    IRequestHandler<DeleteRefreshTokenCommand>
{
    private readonly IRefreshTokenRepository _repo;
    private readonly IUnitOfWork _uow;

    public RefreshTokenHandlers(IRefreshTokenRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<IReadOnlyList<RefreshTokenDto>> Handle(GetRefreshTokensQuery request, CancellationToken ct) => (await _repo.ListAsync(ct)).Select(x => x.ToDto()).ToList();
    public async Task<RefreshTokenDto> Handle(GetRefreshTokenQuery request, CancellationToken ct) => (await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("RefreshToken", request.Id)).ToDto();
    public async Task<RefreshTokenDto> Handle(CreateRefreshTokenCommand request, CancellationToken ct)
    {
        var entity = new RefreshToken { UserId = request.UserId, TokenHash = request.TokenHash, ExpiresAt = request.ExpiresAt };
        await _repo.CreateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<RefreshTokenDto> Handle(UpdateRefreshTokenCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct) ?? throw new NotFoundException("RefreshToken", request.Id);
        entity.ExpiresAt = request.ExpiresAt;
        entity.RevokedAt = request.RevokedAt;
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task Handle(DeleteRefreshTokenCommand request, CancellationToken ct)
    {
        await _repo.DeleteAsync(request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }
}

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
}

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
}

public class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Resource).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Action).NotEmpty().MaximumLength(80);
    }
}

public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Resource).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Action).NotEmpty().MaximumLength(80);
    }
}

public class CreateRolePermissionCommandValidator : AbstractValidator<CreateRolePermissionCommand>
{
    public CreateRolePermissionCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class UpdateRolePermissionCommandValidator : AbstractValidator<UpdateRolePermissionCommand>
{
    public UpdateRolePermissionCommandValidator()
    {
        RuleFor(x => x.RoleId).NotEmpty();
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class CreateUserPermissionCommandValidator : AbstractValidator<CreateUserPermissionCommand>
{
    public CreateUserPermissionCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class UpdateUserPermissionCommandValidator : AbstractValidator<UpdateUserPermissionCommand>
{
    public UpdateUserPermissionCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PermissionId).NotEmpty();
    }
}

public class CreateRefreshTokenCommandValidator : AbstractValidator<CreateRefreshTokenCommand>
{
    public CreateRefreshTokenCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.TokenHash).NotEmpty().MaximumLength(256);
        RuleFor(x => x.ExpiresAt).GreaterThan(DateTime.UtcNow);
    }
}
