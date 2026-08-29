using CommunityToolkit.Mvvm.ComponentModel;
using TaskManagement.Desktop.Application.Abstractions;
using TaskManagement.Desktop.Contracts.Auth;

namespace TaskManagement.Desktop.Application.Services;

public sealed partial class SessionManager : ObservableObject
{
    private readonly IAuthApiClient _authApiClient;
    private readonly ITokenStorage _tokenStorage;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    [ObservableProperty]
    private StoredSession? _currentSession;

    public bool IsAuthenticated => CurrentSession is not null;
    public string Username => CurrentSession?.Username ?? string.Empty;

    public SessionManager(IAuthApiClient authApiClient, ITokenStorage tokenStorage)
    {
        _authApiClient = authApiClient;
        _tokenStorage = tokenStorage;
    }

    partial void OnCurrentSessionChanged(StoredSession? value)
    {
        OnPropertyChanged(nameof(IsAuthenticated));
        OnPropertyChanged(nameof(Username));
    }

    public async Task LoginAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var response = await _authApiClient.LoginAsync(new LoginRequest(email, password), cancellationToken);

        var session = new StoredSession(response.Id, response.Username, response.Email, response.AccessToken, response.RefreshToken);

        await _tokenStorage.SaveAsync(session, cancellationToken);

        CurrentSession = session;
    }

    public async Task RestoreSessionAsync(CancellationToken cancellationToken = default)
    {
        CurrentSession = await _tokenStorage.LoadAsync(cancellationToken);
    }

    public async Task<bool> RefreshAsync(CancellationToken cancellationToken = default)
    {
        var sessionAtCallTime = CurrentSession;
        if (sessionAtCallTime is null)
            return false;

        await _refreshLock.WaitAsync(cancellationToken);
        try
        {
            // Otro caller ya pudo haber refrescado mientras esperábamos el lock.
            if (CurrentSession is not null && CurrentSession.RefreshToken != sessionAtCallTime.RefreshToken)
                return true;

            var response = await _authApiClient.RefreshAsync(new RefreshTokenRequest(sessionAtCallTime.RefreshToken), cancellationToken);

            var newSession = new StoredSession(response.Id, response.Username, response.Email, response.AccessToken, response.RefreshToken);

            await _tokenStorage.SaveAsync(newSession, cancellationToken);

            CurrentSession = newSession;
            return true;
        }
        catch (ApiException)
        {
            await _tokenStorage.ClearAsync(cancellationToken);
            CurrentSession = null;
            return false;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        if (CurrentSession is not null)
        {
            try
            {
                await _authApiClient.LogoutAsync(new LogoutRequest(CurrentSession.RefreshToken), cancellationToken);
            }
            catch (Exception)
            {
                // Revocar en el backend es best-effort: la sesión local se limpia igual.
            }
        }

        await _tokenStorage.ClearAsync(cancellationToken);
        CurrentSession = null;
    }
}
