using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using FluentValidation;
using MediatR;

namespace AINoteApp.Application.Features.Users;

public record GetUsersPagedQuery(
    string? Search,
    string? Role,
    PlanType? Plan,
    bool? IsActive,
    int Page,
    int PageSize) : IRequest<PagedResultDto<UserListItemDto>>;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDetailDto>;
public record GetCurrentUserProfileQuery(Guid Id) : IRequest<UserDetailDto>;

public record CreateUserCommand(
    string Email,
    string Password,
    string FullName,
    string? AvatarUrl,
    string Role,
    PlanType Plan,
    Guid ActorUserId) : IRequest<UserDetailDto>;

public record UpdateUserCommand(Guid Id, string FullName, string? AvatarUrl) : IRequest<UserDetailDto>;
public record UpdateUserStatusCommand(Guid Id, bool IsActive, Guid ActorUserId) : IRequest<UserDetailDto>;
public record UpdateUserRoleCommand(Guid Id, string Role, Guid ActorUserId) : IRequest<UserDetailDto>;
public record UpdateUserPlanCommand(Guid Id, PlanType Plan, Guid ActorUserId) : IRequest<UserDetailDto>;
public record DeleteUserCommand(Guid Id, Guid ActorUserId) : IRequest;
public record RestoreUserCommand(Guid Id, Guid ActorUserId) : IRequest<UserDetailDto>;
public record ChangePasswordCommand(Guid Id, string CurrentPassword, string NewPassword) : IRequest;
public record ResetPasswordCommand(Guid Id, string NewPassword, Guid ActorUserId) : IRequest;

public class UserManagementHandlers :
    IRequestHandler<GetUsersPagedQuery, PagedResultDto<UserListItemDto>>,
    IRequestHandler<GetUserByIdQuery, UserDetailDto>,
    IRequestHandler<GetCurrentUserProfileQuery, UserDetailDto>,
    IRequestHandler<CreateUserCommand, UserDetailDto>,
    IRequestHandler<UpdateUserCommand, UserDetailDto>,
    IRequestHandler<UpdateUserStatusCommand, UserDetailDto>,
    IRequestHandler<UpdateUserRoleCommand, UserDetailDto>,
    IRequestHandler<UpdateUserPlanCommand, UserDetailDto>,
    IRequestHandler<DeleteUserCommand>,
    IRequestHandler<RestoreUserCommand, UserDetailDto>,
    IRequestHandler<ChangePasswordCommand>,
    IRequestHandler<ResetPasswordCommand>
{
    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasher _hasher;
    private readonly IGenericRepository<AuditLog> _auditLogs;

    public UserManagementHandlers(IUnitOfWork uow, IPasswordHasher hasher, IGenericRepository<AuditLog> auditLogs)
    {
        _uow = uow;
        _hasher = hasher;
        _auditLogs = auditLogs;
    }

    public async Task<PagedResultDto<UserListItemDto>> Handle(GetUsersPagedQuery request, CancellationToken ct)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var query = (await _uow.Users.GetAllIncludingDeletedAsync(ct)).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();
            query = query.Where(x =>
                x.Email.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var role = request.Role.Trim();
            query = query.Where(x => string.Equals(GetRoleName(x), role, StringComparison.OrdinalIgnoreCase));
        }

        if (request.Plan.HasValue)
            query = query.Where(x => x.PlanType == request.Plan.Value);

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        var total = query.Count();
        var items = query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(ToListItem)
            .ToList();

        return new PagedResultDto<UserListItemDto>(items, page, pageSize, total);
    }

    public async Task<UserDetailDto> Handle(GetUserByIdQuery request, CancellationToken ct)
        => ToDetail(await GetUserAsync(request.Id, ct));

    public async Task<UserDetailDto> Handle(GetCurrentUserProfileQuery request, CancellationToken ct)
        => ToDetail(await GetUserAsync(request.Id, ct));

    public async Task<UserDetailDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var email = request.Email.ToLowerInvariant().Trim();
        if (await _uow.Users.ExistsByEmailAsync(email, ct))
            throw new ConflictException("Email đã tồn tại.");

        var role = ParseRole(request.Role);
        var roleEntity = await _uow.Roles.GetByNameAsync(role.ToString(), ct)
            ?? throw new ValidationException($"Role '{role}' chưa được seed.");

        var user = new User
        {
            Email = email,
            PasswordHash = _hasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            AvatarUrl = request.AvatarUrl,
            Role = role,
            RoleId = roleEntity.Id,
            PlanType = request.Plan,
            IsActive = true,
            AiUsageToday = 0,
            AiUsageResetDate = DateTime.UtcNow.Date
        };

        await _uow.Users.CreateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, "users.create", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task<UserDetailDto> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        user.FullName = request.FullName.Trim();
        user.AvatarUrl = request.AvatarUrl;
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task<UserDetailDto> Handle(UpdateUserStatusCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        if (!request.IsActive)
            await EnsureCanModifySuperAdminAsync(user, request.ActorUserId, "Không thể khóa SuperAdmin cuối cùng hoặc khóa chính mình.", ct);

        user.IsActive = request.IsActive;
        await _uow.Users.UpdateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, request.IsActive ? "users.activate" : "users.deactivate", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task<UserDetailDto> Handle(UpdateUserRoleCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        var newRole = ParseRole(request.Role);
        if (newRole != UserRole.SuperAdmin)
            await EnsureCanModifySuperAdminAsync(user, request.ActorUserId, "Không thể hạ quyền SuperAdmin cuối cùng hoặc hạ quyền chính mình.", ct);

        var roleEntity = await _uow.Roles.GetByNameAsync(newRole.ToString(), ct)
            ?? throw new ValidationException($"Role '{newRole}' chưa được seed.");
        user.Role = newRole;
        user.RoleId = roleEntity.Id;
        user.AssignedRole = roleEntity;
        await _uow.Users.UpdateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, "users.update_role", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task<UserDetailDto> Handle(UpdateUserPlanCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        user.PlanType = request.Plan;
        await _uow.Users.UpdateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, "users.update_plan", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        await EnsureCanModifySuperAdminAsync(user, request.ActorUserId, "Không thể xóa SuperAdmin cuối cùng hoặc xóa chính mình.", ct);
        await _uow.Users.DeleteAsync(request.Id, ct);
        await AddAuditAsync(request.ActorUserId, "users.delete", "User", request.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<UserDetailDto> Handle(RestoreUserCommand request, CancellationToken ct)
    {
        var user = await _uow.Users.GetByIdIncludingDeletedAsync(request.Id, ct)
            ?? throw new NotFoundException("User", request.Id);
        user.IsDeleted = false;
        user.DeletedAt = null;
        user.UpdatedAt = DateTime.UtcNow;
        await _uow.Users.UpdateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, "users.restore", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return ToDetail(user);
    }

    public async Task Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        if (!_hasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Mật khẩu hiện tại không đúng.");

        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _uow.Users.UpdateAsync(user, ct);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var user = await GetUserAsync(request.Id, ct);
        user.PasswordHash = _hasher.Hash(request.NewPassword);
        await _uow.Users.UpdateAsync(user, ct);
        await AddAuditAsync(request.ActorUserId, "users.reset_password", "User", user.Id, ct);
        await _uow.SaveChangesAsync(ct);
    }

    private async Task<User> GetUserAsync(Guid id, CancellationToken ct)
        => await _uow.Users.GetByIdAsync(id, ct) ?? throw new NotFoundException("User", id);

    private async Task EnsureCanModifySuperAdminAsync(User target, Guid actorUserId, string message, CancellationToken ct)
    {
        if (target.Id == actorUserId && target.Role == UserRole.SuperAdmin)
            throw new ForbiddenAccessException(message);

        if (target.Role != UserRole.SuperAdmin)
            return;

        var activeSuperAdminCount = (await _uow.Users.GetAllAsync(ct))
            .Count(x => x.Role == UserRole.SuperAdmin && x.IsActive);
        if (activeSuperAdminCount <= 1)
            throw new ForbiddenAccessException(message);
    }

    private Task AddAuditAsync(Guid actorUserId, string action, string targetType, Guid targetId, CancellationToken ct)
        => _auditLogs.CreateAsync(new AuditLog
        {
            UserId = actorUserId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId
        }, ct);

    private static UserRole ParseRole(string role)
    {
        if (Enum.TryParse<UserRole>(role, ignoreCase: true, out var parsed))
            return parsed;

        throw new ValidationException("Role chỉ được là SuperAdmin, Admin hoặc User.");
    }

    private static string GetRoleName(User user) => user.AssignedRole?.Name ?? user.Role.ToString();

    private static UserDetailDto ToDetail(User user)
        => new(
            user.Id,
            user.Email,
            user.FullName,
            user.AvatarUrl,
            GetRoleName(user),
            user.RoleId,
            user.PlanType.ToString(),
            user.IsActive,
            user.AiUsageToday,
            user.AiUsageResetDate,
            user.CreatedAt,
            user.UpdatedAt,
            user.DeletedAt,
            user.IsDeleted);

    private static UserListItemDto ToListItem(User user)
        => new(
            user.Id,
            user.Email,
            user.FullName,
            user.AvatarUrl,
            GetRoleName(user),
            user.PlanType.ToString(),
            user.IsActive,
            user.CreatedAt,
            user.UpdatedAt);
}

public class GetUsersPagedQueryValidator : AbstractValidator<GetUsersPagedQuery>
{
    public GetUsersPagedQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
    }
}

public class UpdateUserStatusCommandValidator : AbstractValidator<UpdateUserStatusCommand>
{
    public UpdateUserStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class UpdateUserRoleCommandValidator : AbstractValidator<UpdateUserRoleCommand>
{
    public UpdateUserRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Role).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class UpdateUserPlanCommandValidator : AbstractValidator<UpdateUserPlanCommand>
{
    public UpdateUserPlanCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class RestoreUserCommandValidator : AbstractValidator<RestoreUserCommand>
{
    public RestoreUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
    }
}

public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6);
        RuleFor(x => x.ActorUserId).NotEmpty();
    }
}
