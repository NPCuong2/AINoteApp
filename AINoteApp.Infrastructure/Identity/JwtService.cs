using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AINoteApp.Application.Interfaces;
using AINoteApp.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AINoteApp.Infrastructure.Identity;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;
    public JwtService(IConfiguration config) => _config = config;

    public string GenerateAccessToken(User user)
    {
        var role = user.AssignedRole?.Name ?? user.Role.ToString();
        var plan = user.PlanType.ToString();
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim("UserId", user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("Email", user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim("Role", role),
            new Claim(ClaimTypes.Role, role),
            new Claim("Plan", plan),
            new Claim("plan", plan),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
        };
        return CreateToken(claims, _config["Jwt:AccessSecret"]!,
            int.Parse(_config["Jwt:AccessTokenMinutes"]!));
    }

    public string GenerateRefreshToken(User user)
    {
        var claims = new[] { new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()) };
        return CreateToken(claims, _config["Jwt:RefreshSecret"]!,
            int.Parse(_config["Jwt:RefreshTokenDays"]!) * 24 * 60);
    }

    public DateTime GetRefreshTokenExpiry()
        => DateTime.UtcNow.AddDays(int.Parse(_config["Jwt:RefreshTokenDays"]!));

    public Guid? ValidateRefreshToken(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:RefreshSecret"]!));
            handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out var validated);
            var jwt = (JwtSecurityToken)validated;
            return Guid.Parse(jwt.Subject);
        }
        catch { return null; }
    }

    private string CreateToken(Claim[] claims, string secret, int minutes)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
