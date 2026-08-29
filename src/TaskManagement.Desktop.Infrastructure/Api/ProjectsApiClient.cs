using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Projects;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class ProjectsApiClient : IProjectsApiClient
{
    private readonly HttpClient _httpClient;

    public ProjectsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PagedResult<ProjectListItem>> GetProjectsAsync(int page = 1, int limit = 50, bool owner = true, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Projects?page={page}&limit={limit}&owner={owner}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<ProjectListItem>>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<ProjectDetailResult> GetProjectByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Projects/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ProjectDetailResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<ProjectDetailResult> CreateProjectAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/Projects", request, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ProjectDetailResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<ProjectDetailResult> UpdateProjectAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/Projects/{id}", request, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<ProjectDetailResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/Projects/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }

    public async Task<List<ProjectMemberItem>> GetProjectMembersAsync(int projectId, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Projects/{projectId}/members", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<List<ProjectMemberItem>>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }
}
