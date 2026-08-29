using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Users;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class UsersApiClient : IUsersApiClient
{
    private readonly HttpClient _httpClient;

    public UsersApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PagedResult<UserListItem>> SearchUsersAsync(string search, int page = 1, int limit = 10, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Users?page={page}&limit={limit}&search={Uri.EscapeDataString(search)}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<UserListItem>>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }
}
