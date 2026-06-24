using AINoteApp.API.Authorization;
using AINoteApp.Application.Common.Exceptions;
using AINoteApp.Application.DTOs;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[RequirePermission("admin.access")]
[ApiController]
[Route("api/admin")]
public class RbacController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ICurrentUserService _currentUser;
    private readonly IGenericRepository<AuditLog> _auditLogs;

    public RbacController(IUnitOfWork uow, ICurrentUserService currentUser, IGenericRepository<AuditLog> auditLogs)
    {
        _uow = uow;
        _currentUser = currentUser;
        _auditLogs = auditLogs;
    }

    [HttpGet("roles")]
    [RequirePermission("roles.read")]
    public async Task<IActionResult> GetRoles(CancellationToken ct)
        => Ok((await _uow.Roles.ListAsync(ct)).Select(ToDto));

    [HttpGet("roles/{id:guid}")]
    [RequirePermission("roles.read")]
    public async Task<IActionResult> GetRole(Guid id, CancellationToken ct)
        => Ok(ToDto(await _uow.Roles.GetByIdAsync(id, ct) ?? throw new NotFoundException("Role", id)));

    [HttpPost("roles")]
    [RequirePermission("roles.manage")]
    public async Task<IActionResult> CreateRole([FromBody] RoleRequest req, CancellationToken ct)
    {
        if (await _uow.Roles.GetByNameAsync(req.Name.Trim(), ct) is not null)
            throw new ConflictException("Role đã tồn tại.");

        var role = new Role { Name = req.Name.Trim(), Description = req.Description, IsSystem = req.IsSystem };
        await _uow.Roles.CreateAsync(role, ct);
        await AddAuditAsync("roles.create", "Role", role.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetRole), new { id = role.Id }, ToDto(role));
    }

    [HttpPut("roles/{id:guid}")]
    [RequirePermission("roles.manage")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] RoleRequest req, CancellationToken ct)
    {
        var role = await _uow.Roles.GetByIdAsync(id, ct) ?? throw new NotFoundException("Role", id);
        role.Name = req.Name.Trim();
        role.Description = req.Description;
        role.IsSystem = req.IsSystem;
        await _uow.Roles.UpdateAsync(role, ct);
        await AddAuditAsync("roles.update", "Role", role.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return Ok(ToDto(role));
    }

    [HttpDelete("roles/{id:guid}")]
    [RequirePermission("roles.manage")]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken ct)
    {
        var role = await _uow.Roles.GetByIdAsync(id, ct) ?? throw new NotFoundException("Role", id);
        if (role.IsSystem)
            throw new ForbiddenAccessException("Không được xóa role hệ thống.");

        await _uow.Roles.DeleteAsync(id, ct);
        await AddAuditAsync("roles.delete", "Role", id, ct);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("permissions")]
    [RequirePermission("permissions.read")]
    public async Task<IActionResult> GetPermissions(CancellationToken ct)
        => Ok((await _uow.Permissions.ListAsync(ct)).Select(ToDto));

    [HttpPost("roles/{roleId:guid}/permissions/{permissionId:guid}")]
    [RequirePermission("permissions.manage")]
    public async Task<IActionResult> AddRolePermission(Guid roleId, Guid permissionId, CancellationToken ct)
    {
        _ = await _uow.Roles.GetByIdAsync(roleId, ct) ?? throw new NotFoundException("Role", roleId);
        _ = await _uow.Permissions.GetByIdAsync(permissionId, ct) ?? throw new NotFoundException("Permission", permissionId);

        var existing = (await _uow.RolePermissions.ListAsync(ct))
            .FirstOrDefault(x => x.RoleId == roleId && x.PermissionId == permissionId);
        if (existing is not null)
            return Ok(ToDto(existing));

        var rolePermission = new RolePermission { RoleId = roleId, PermissionId = permissionId };
        await _uow.RolePermissions.CreateAsync(rolePermission, ct);
        await AddAuditAsync("permissions.add_to_role", "Role", roleId, ct);
        await _uow.SaveChangesAsync(ct);
        return Ok(ToDto(rolePermission));
    }

    [HttpDelete("roles/{roleId:guid}/permissions/{permissionId:guid}")]
    [RequirePermission("permissions.manage")]
    public async Task<IActionResult> RemoveRolePermission(Guid roleId, Guid permissionId, CancellationToken ct)
    {
        var existing = (await _uow.RolePermissions.ListAsync(ct))
            .FirstOrDefault(x => x.RoleId == roleId && x.PermissionId == permissionId)
            ?? throw new NotFoundException("RolePermission", $"{roleId}:{permissionId}");

        await _uow.RolePermissions.DeleteAsync(existing.Id, ct);
        await AddAuditAsync("permissions.remove_from_role", "Role", roleId, ct);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("users/{userId:guid}/permissions")]
    [RequirePermission("permissions.read")]
    public async Task<IActionResult> GetUserPermissions(Guid userId, CancellationToken ct)
    {
        _ = await _uow.Users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User", userId);
        return Ok((await _uow.UserPermissions.ListAsync(ct)).Where(x => x.UserId == userId).Select(ToDto));
    }

    [HttpPost("users/{userId:guid}/permissions")]
    [RequirePermission("permissions.manage")]
    public async Task<IActionResult> AddUserPermission(Guid userId, [FromBody] UserPermissionRequest req, CancellationToken ct)
    {
        _ = await _uow.Users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User", userId);
        _ = await _uow.Permissions.GetByIdAsync(req.PermissionId, ct) ?? throw new NotFoundException("Permission", req.PermissionId);

        var existing = (await _uow.UserPermissions.ListAsync(ct))
            .FirstOrDefault(x => x.UserId == userId && x.PermissionId == req.PermissionId);
        if (existing is not null)
        {
            existing.IsGranted = req.IsGranted;
            await _uow.UserPermissions.UpdateAsync(existing, ct);
            await AddAuditAsync("permissions.update_user", "User", userId, ct);
            await _uow.SaveChangesAsync(ct);
            return Ok(ToDto(existing));
        }

        var userPermission = new UserPermission { UserId = userId, PermissionId = req.PermissionId, IsGranted = req.IsGranted };
        await _uow.UserPermissions.CreateAsync(userPermission, ct);
        await AddAuditAsync("permissions.add_to_user", "User", userId, ct);
        await _uow.SaveChangesAsync(ct);
        return Ok(ToDto(userPermission));
    }

    [HttpDelete("users/{userId:guid}/permissions/{permissionId:guid}")]
    [RequirePermission("permissions.manage")]
    public async Task<IActionResult> RemoveUserPermission(Guid userId, Guid permissionId, CancellationToken ct)
    {
        var existing = (await _uow.UserPermissions.ListAsync(ct))
            .FirstOrDefault(x => x.UserId == userId && x.PermissionId == permissionId)
            ?? throw new NotFoundException("UserPermission", $"{userId}:{permissionId}");

        await _uow.UserPermissions.DeleteAsync(existing.Id, ct);
        await AddAuditAsync("permissions.remove_from_user", "User", userId, ct);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }

    private Task AddAuditAsync(string action, string targetType, Guid targetId, CancellationToken ct)
        => _auditLogs.CreateAsync(new AuditLog
        {
            UserId = _currentUser.UserId,
            Action = action,
            TargetType = targetType,
            TargetId = targetId
        }, ct);

    private static RoleDto ToDto(Role role)
        => new(role.Id, role.Name, role.Description, role.IsSystem, role.CreatedAt, role.UpdatedAt);

    private static PermissionDto ToDto(Permission permission)
        => new(permission.Id, permission.Name, permission.Resource, permission.Action, permission.Description, permission.CreatedAt, permission.UpdatedAt);

    private static RolePermissionDto ToDto(RolePermission rolePermission)
        => new(rolePermission.Id, rolePermission.RoleId, rolePermission.PermissionId, rolePermission.CreatedAt);

    private static UserPermissionDto ToDto(UserPermission userPermission)
        => new(userPermission.Id, userPermission.UserId, userPermission.PermissionId, userPermission.IsGranted, userPermission.CreatedAt);
}

public record RoleRequest(string Name, string? Description, bool IsSystem);
public record UserPermissionRequest(Guid PermissionId, bool IsGranted = true);
