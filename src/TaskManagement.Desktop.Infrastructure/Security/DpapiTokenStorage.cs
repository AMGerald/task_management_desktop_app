using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using TaskManagement.Desktop.Application.Abstractions;

namespace TaskManagement.Desktop.Infrastructure.Security;

public sealed class DpapiTokenStorage : ITokenStorage
{
    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "TaskManagementDesktop",
        "session.dat");

    public async Task SaveAsync(StoredSession session, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

        var plainBytes = JsonSerializer.SerializeToUtf8Bytes(session);
        var encryptedBytes = ProtectedData.Protect(plainBytes, optionalEntropy: null, DataProtectionScope.CurrentUser);

        await File.WriteAllBytesAsync(FilePath, encryptedBytes, cancellationToken);
    }

    public async Task<StoredSession?> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(FilePath))
            return null;

        try
        {
            var encryptedBytes = await File.ReadAllBytesAsync(FilePath, cancellationToken);
            var plainBytes = ProtectedData.Unprotect(encryptedBytes, optionalEntropy: null, DataProtectionScope.CurrentUser);

            return JsonSerializer.Deserialize<StoredSession>(plainBytes);
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException or IOException)
        {
            return null;
        }
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        if (File.Exists(FilePath))
            File.Delete(FilePath);

        return Task.CompletedTask;
    }
}
