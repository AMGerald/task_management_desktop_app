namespace TaskManagement.Desktop.Contracts.Notifications;

public sealed record NotificationListItem(int Id, string Title, string Message, bool Read, int? TaskId, int? ProjectId);
