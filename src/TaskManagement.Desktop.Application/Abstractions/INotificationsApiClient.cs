using TaskManagement.Desktop.Contracts.Notifications;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface INotificationsApiClient
{
    Task<NotificationListResult> GetNotificationsAsync(int? nextCursorId = null, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default);
}
