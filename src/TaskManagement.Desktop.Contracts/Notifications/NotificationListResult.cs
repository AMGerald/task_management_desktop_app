namespace TaskManagement.Desktop.Contracts.Notifications;

public sealed record NotificationListResult(int? NextCursorId, bool HasMore, List<NotificationListItem> Notifications);
