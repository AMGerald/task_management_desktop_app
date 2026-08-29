namespace TaskManagement.Desktop.Contracts.Auth;

public sealed record RefreshTokenResponse(int Id, string Username, string Email, string AccessToken, string RefreshToken);
