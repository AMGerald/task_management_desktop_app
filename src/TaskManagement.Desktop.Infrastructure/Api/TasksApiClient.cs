using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Common;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class TasksApiClient : ITasksApiClient
{
    private readonly HttpClient _httpClient;

    public TasksApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PagedResult<TaskListItem>> GetTasksByProjectAsync(int projectId, int page = 1, int limit = 50, TaskItemStatus? status = null, CancellationToken cancellationToken = default)
    {
        var url = $"api/Task/by_project/{projectId}?page={page}&limit={limit}";
        if (status.HasValue)
            url += $"&status={status.Value}";

        using var response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<TaskListItem>>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<TaskDetailResult> GetTaskByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Task/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<TaskDetailResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<CreateTaskResult> CreateTaskAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent
        {
            { new StringContent(request.ProjectId.ToString()), "ProjectId" },
            { new StringContent(request.Name), "Name" },
            { new StringContent(request.Description), "Description" },
            { new StringContent(ToUtc(request.EndDate).ToString("o")), "EndDate" },
            { new StringContent(request.UserAssignedId.ToString()), "UserAssignedId" }
        };

        if (request.StartDate.HasValue)
            content.Add(new StringContent(ToUtc(request.StartDate.Value).ToString("o")), "StartDate");

        using var response = await _httpClient.PostAsync("api/Task", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<CreateTaskResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task<UpdateTaskResult> UpdateTaskAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedRequest = request with
        {
            StartDate = request.StartDate.HasValue ? ToUtc(request.StartDate.Value) : null,
            EndDate = request.EndDate.HasValue ? ToUtc(request.EndDate.Value) : null
        };

        using var response = await _httpClient.PutAsJsonAsync($"api/Task/{id}", normalizedRequest, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<UpdateTaskResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task UpdateTaskStatusAsync(int id, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PatchAsJsonAsync($"api/Task/update_status/{id}", request, ApiResponseHandling.JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }

    public async Task DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/Task/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }

    private static DateTime ToUtc(DateTime date) => DateTime.SpecifyKind(date, DateTimeKind.Utc);
}
