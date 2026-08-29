using System.Net;
using System.Net.Http.Headers;
using TaskManagement.Desktop.Application.Services;

namespace TaskManagement.Desktop.Infrastructure.Api;

public sealed class AuthHeaderHandler : DelegatingHandler
{
    private readonly SessionManager _sessionManager;

    public AuthHeaderHandler(SessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var session = _sessionManager.CurrentSession;

        if (session is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || session is null)
            return response;

        var refreshed = await _sessionManager.RefreshAsync(cancellationToken);
        if (!refreshed)
            return response; // Refresh también inválido: se propaga el 401 original.

        response.Dispose();

        var newAccessToken = _sessionManager.CurrentSession!.AccessToken;
        var retryRequest = await CloneRequestAsync(request, newAccessToken);
        return await base.SendAsync(retryRequest, cancellationToken);
    }

    private static async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request, string accessToken)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version
        };

        if (request.Content is not null)
        {
            var bytes = await request.Content.ReadAsByteArrayAsync();
            clone.Content = new ByteArrayContent(bytes);

            foreach (var header in request.Content.Headers)
                clone.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        foreach (var header in request.Headers)
        {
            if (header.Key == "Authorization")
                continue;

            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        foreach (var option in request.Options)
            clone.Options.TryAdd(option.Key, option.Value);

        clone.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        return clone;
    }
}
