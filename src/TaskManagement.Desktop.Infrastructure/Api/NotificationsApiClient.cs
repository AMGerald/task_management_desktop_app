using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Notifications;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class NotificationsApiClient : INotificationsApiClient
{
    private readonly HttpClient _httpClient;

    public NotificationsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<NotificationListResult> GetNotificationsAsync(int? nextCursorId = null, CancellationToken cancellationToken = default)
    {
        var url = nextCursorId.HasValue
            ? $"api/Notifications?nextCursorId={nextCursorId.Value}"
            : "api/Notifications";

        using var response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<NotificationListResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken = default)
    {
        using var content = new StringContent(string.Empty);
        using var response = await _httpClient.PatchAsync($"api/Notifications/{id}/read", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }
}
