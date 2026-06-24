using AINoteApp.API.Authorization;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AINoteApp.API.Controllers;

[Authorize]
[RequirePermission("admin.access")]
[ApiController]
[Route("api/admin")]
public class AdminController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public AdminController(IUnitOfWork uow) => _uow = uow;

    [HttpGet("stats/overview")]
    public async Task<IActionResult> Overview(CancellationToken ct)
    {
        var users = (await _uow.Users.GetAllAsync(ct)).ToList();
        return Ok(new
        {
            totalUsers = users.Count,
            superAdmins = users.Count(u => u.Role == UserRole.SuperAdmin),
            admins = users.Count(u => u.Role == UserRole.Admin),
            regularUsers = users.Count(u => u.Role == UserRole.User),
            freeUsers = users.Count(u => u.PlanType == PlanType.Free),
            premiumUsers = users.Count(u => u.PlanType == PlanType.Premium),
            proTeamUsers = users.Count(u => u.PlanType == PlanType.ProTeam),
            activeUsers = users.Count(u => u.IsActive)
        });
    }
}
