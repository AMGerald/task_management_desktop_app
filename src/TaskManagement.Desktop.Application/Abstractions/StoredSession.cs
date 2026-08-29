namespace TaskManagement.Desktop.Application.Abstractions;

public sealed record StoredSession(int UserId, string Username, string Email, string AccessToken, string RefreshToken);
