using System.Security.Claims;
using AINoteApp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace AINoteApp.API.Authorization;

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly AppDbContext _db;

    public PermissionAuthorizationHandler(AppDbContext db) => _db = db;

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.IsInRole("SuperAdmin"))
        {
            context.Succeed(requirement);
            return;
        }

        var userIdValue = context.User.FindFirstValue("UserId")
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");
        if (!Guid.TryParse(userIdValue, out var userId))
            return;

        var user = await _db.Users
            .Include(x => x.UserPermissions)
                .ThenInclude(x => x.Permission)
            .Include(x => x.AssignedRole)
                .ThenInclude(x => x!.RolePermissions)
                    .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user is null || !user.IsActive)
            return;

        var userPermission = user.UserPermissions
            .FirstOrDefault(x => x.Permission.Name == requirement.Permission);
        if (userPermission is { IsGranted: false })
            return;

        if (userPermission is { IsGranted: true })
        {
            context.Succeed(requirement);
            return;
        }

        if (user.AssignedRole?.RolePermissions.Any(x => x.Permission.Name == requirement.Permission) == true)
            context.Succeed(requirement);
    }
}
