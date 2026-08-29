using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Notifications;

namespace TaskManagement.Desktop.ViewModels;

public sealed partial class NotificationsViewModel : ObservableObject
{
    private readonly INotificationsApiClient _notificationsApiClient;
    private readonly INavigationService _navigationService;

    private int? _nextCursorId;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _hasMore;

    public ObservableCollection<NotificationListItem> Notifications { get; } = [];

    public bool HasNoNotifications => !IsBusy && ErrorMessage is null && Notifications.Count == 0;

    public NotificationsViewModel(INotificationsApiClient notificationsApiClient, INavigationService navigationService)
    {
        _notificationsApiClient = notificationsApiClient;
        _navigationService = navigationService;

        _ = LoadFirstPageAsync();
    }

    private async Task LoadFirstPageAsync()
    {
        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await _notificationsApiClient.GetNotificationsAsync();

            Notifications.Clear();
            foreach (var notification in result.Notifications)
                Notifications.Add(notification);

            _nextCursorId = result.NextCursorId;
            HasMore = result.HasMore;
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(HasNoNotifications));
        }
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        if (!HasMore || IsBusy)
            return;

        IsBusy = true;
        ErrorMessage = null;

        try
        {
            var result = await _notificationsApiClient.GetNotificationsAsync(_nextCursorId);

            foreach (var notification in result.Notifications)
                Notifications.Add(notification);

            _nextCursorId = result.NextCursorId;
            HasMore = result.HasMore;
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "No se pudo conectar con el servidor.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenNotification(NotificationListItem notification)
    {
        if (!notification.Read)
        {
            try
            {
                await _notificationsApiClient.MarkAsReadAsync(notification.Id);

                var index = Notifications.IndexOf(notification);
                if (index >= 0)
                    Notifications[index] = notification with { Read = true };
            }
            catch (Exception)
            {
                // Marcar como leída es best-effort; si falla, la notificación sigue navegable.
            }
        }

        if (notification.ProjectId.HasValue)
            _navigationService.NavigateTo<ProjectDetailViewModel>(notification.ProjectId.Value);
    }
}
