namespace AINoteApp.Application.DTOs;

public record LoginRequest(string Email, string Password);
public record RegisterRequest(string Email, string Password, string FullName);
public record AuthResponse(string AccessToken, string RefreshToken, UserDto User);
public record RefreshRequest(string RefreshToken);
public record LogoutRequest(string RefreshToken);
public record RevokeRefreshTokenRequest(string RefreshToken);
