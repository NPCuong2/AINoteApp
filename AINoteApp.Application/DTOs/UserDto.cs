using AINoteApp.Domain.Enums;

namespace AINoteApp.Application.DTOs;

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    string? AvatarUrl,
    string Role,
    bool IsActive,
    DateTime CreatedAt,
    string Plan = "Free",
    DateTime? UpdatedAt = null
);

public record UserDetailDto(
    Guid Id,
    string Email,
    string FullName,
    string? AvatarUrl,
    string Role,
    Guid? RoleId,
    string Plan,
    bool IsActive,
    int AiUsageToday,
    DateTime AiUsageResetDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DeletedAt,
    bool IsDeleted);

public record UserListItemDto(
    Guid Id,
    string Email,
    string FullName,
    string? AvatarUrl,
    string Role,
    string Plan,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public record UpdateUserRequest(string FullName, string? AvatarUrl);
public record UpdateUserStatusRequest(bool IsActive);
public record UpdateUserRoleRequest(string Role);
public record UpdateUserPlanRequest(PlanType Plan);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public record ResetPasswordRequest(string NewPassword);
