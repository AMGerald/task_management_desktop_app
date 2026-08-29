namespace TaskManagement.Desktop.Application.Abstractions;

public interface ITokenStorage
{
    Task SaveAsync(StoredSession session, CancellationToken cancellationToken = default);
    Task<StoredSession?> LoadAsync(CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
