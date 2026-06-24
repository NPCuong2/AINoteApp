using System.Security.Claims;
using AINoteApp.Application.Interfaces;

namespace AINoteApp.API.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public Guid UserId
    {
        get
        {
            var value = User?.FindFirstValue("UserId")
                ?? User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User?.FindFirstValue("sub");

            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new UnauthorizedAccessException("User is not authenticated.");
        }
    }

    public string? Email => User?.FindFirstValue("Email")
        ?? User?.FindFirstValue(ClaimTypes.Email)
        ?? User?.FindFirstValue("email");

    public string Role => User?.FindFirstValue("Role")
        ?? User?.FindFirstValue(ClaimTypes.Role)
        ?? "User";

    public string Plan => User?.FindFirstValue("Plan")
        ?? User?.FindFirstValue("plan")
        ?? "Free";
}
