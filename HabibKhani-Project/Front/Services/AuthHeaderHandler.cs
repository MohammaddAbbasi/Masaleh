using System.Net.Http.Headers;

namespace Front.Services;

public class AuthHeaderHandler : DelegatingHandler
{
    private readonly LocalStorageService _storage;

    public AuthHeaderHandler(LocalStorageService storage)
    {
        _storage = storage;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? token = await _storage.GetStringAsync(JwtAuthStateProvider.TokenStorageKey);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
