namespace AINoteApp.Application.Interfaces;

public interface ICurrentUserService
{
    Guid UserId { get; }
    string? Email { get; }
    string Role { get; }
    string Plan { get; }
    bool IsAuthenticated { get; }
}
