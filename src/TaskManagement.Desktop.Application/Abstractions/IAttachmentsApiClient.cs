using TaskManagement.Desktop.Contracts.Tasks;

namespace TaskManagement.Desktop.Application.Abstractions;

public interface IAttachmentsApiClient
{
    Task<AttachmentResult> UploadAsync(int taskId, Stream content, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<AttachmentFileContent> DownloadAsync(int id, CancellationToken cancellationToken = default);
}
