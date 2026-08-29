using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class InvitationsApiClient : IInvitationsApiClient
{
    private readonly HttpClient _httpClient;

    public InvitationsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PagedResult<InvitationReceivedItem>> GetInvitationsReceivedAsync(int page = 1, int limit = 50, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Projects/invitations_received?page={page}&limit={limit}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<InvitationReceivedItem>>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<CreateInvitationResult> CreateInvitationAsync(CreateInvitationRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Projects/invitations", request, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<CreateInvitationResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<RespondInvitationResult> RespondInvitationAsync(RespondInvitationRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Projects/response_invitation", request, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<RespondInvitationResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }
}
