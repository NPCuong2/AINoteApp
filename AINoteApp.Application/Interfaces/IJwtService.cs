using AINoteApp.Domain.Entities;

namespace AINoteApp.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken(User user);
    DateTime GetRefreshTokenExpiry();
    Guid? ValidateRefreshToken(string token);
}
