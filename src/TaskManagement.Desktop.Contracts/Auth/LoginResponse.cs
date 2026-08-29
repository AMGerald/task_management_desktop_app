namespace TaskManagement.Desktop.Contracts.Auth;

public sealed record LoginResponse(int Id, string Username, string Email, string AccessToken, string RefreshToken);
