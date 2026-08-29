using System.Net.Http.Json;
using System.Text.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Auth;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class AuthApiClient : IAuthApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = ApiResponseHandling.JsonOptions;

    private readonly HttpClient _httpClient;

    public AuthApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request, JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<RefreshTokenResponse> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Auth/refresh", request, JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<RefreshTokenResponse>(JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Auth/logout", request, JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }
}
