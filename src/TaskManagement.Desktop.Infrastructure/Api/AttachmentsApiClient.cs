using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class AttachmentsApiClient : IAttachmentsApiClient
{
    private readonly HttpClient _httpClient;

    public AttachmentsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AttachmentResult> UploadAsync(int taskId, Stream content, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        using var streamContent = new StreamContent(content);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var form = new MultipartFormDataContent
        {
            { new StringContent(taskId.ToString()), "TaskId" },
            { streamContent, "File", fileName }
        };

        using var response = await _httpClient.PostAsync("api/Attachment/for_task", form, cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var result = await response.Content.ReadFromJsonAsync<AttachmentResult>(ApiResponseHandling.JsonOptions, cancellationToken);
        return result ?? throw new ApiException("El servidor devolvió una respuesta vacía.", (int)response.StatusCode);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/Attachment/{id}", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);
    }

    public async Task<AttachmentFileContent> DownloadAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/Attachment/{id}/file", cancellationToken);

        if (!response.IsSuccessStatusCode)
            await ApiResponseHandling.ThrowApiExceptionAsync(response, cancellationToken);

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? "archivo";

        return new AttachmentFileContent(bytes, contentType, fileName);
    }
}
