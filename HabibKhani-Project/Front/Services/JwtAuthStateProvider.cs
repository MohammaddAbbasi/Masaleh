using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace Front.Services;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    public const string TokenStorageKey = "masaleh_jwt_token";

    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
    private readonly LocalStorageService _storage;

    public JwtAuthStateProvider(LocalStorageService storage)
    {
        _storage = storage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        string? token = await _storage.GetStringAsync(TokenStorageKey);
        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(Anonymous);
        }

        ClaimsPrincipal? principal = ParsePrincipal(token);
        if (principal is null)
        {
            await _storage.RemoveAsync(TokenStorageKey);
            return new AuthenticationState(Anonymous);
        }

        return new AuthenticationState(principal);
    }

    public async Task SignInAsync(string token)
    {
        await _storage.SetStringAsync(TokenStorageKey, token);
        ClaimsPrincipal principal = ParsePrincipal(token) ?? Anonymous;
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
    }

    public async Task SignOutAsync()
    {
        await _storage.RemoveAsync(TokenStorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        AuthenticationState state = await GetAuthenticationStateAsync();
        return state.User.Identity?.IsAuthenticated == true;
    }

    private static ClaimsPrincipal? ParsePrincipal(string jwt)
    {
        string[] parts = jwt.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        try
        {
            byte[] payloadBytes = DecodeBase64Url(parts[1]);
            using JsonDocument doc = JsonDocument.Parse(payloadBytes);
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("exp", out JsonElement expElement) && expElement.TryGetInt64(out long expSeconds))
            {
                DateTimeOffset expiry = DateTimeOffset.FromUnixTimeSeconds(expSeconds);
                if (expiry <= DateTimeOffset.UtcNow)
                {
                    return null;
                }
            }

            List<Claim> claims = new();
            foreach (JsonProperty prop in root.EnumerateObject())
            {
                string mappedType = prop.Name switch
                {
                    "role" => ClaimTypes.Role,
                    "name" or "unique_name" => ClaimTypes.Name,
                    "email" => ClaimTypes.Email,
                    "sub" => ClaimTypes.NameIdentifier,
                    _ => prop.Name
                };

                if (prop.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement item in prop.Value.EnumerateArray())
                    {
                        string? val = item.ToString();
                        if (!string.IsNullOrEmpty(val))
                        {
                            claims.Add(new Claim(mappedType, val));
                        }
                    }
                }
                else
                {
                    string? val = prop.Value.ToString();
                    if (!string.IsNullOrEmpty(val))
                    {
                        claims.Add(new Claim(mappedType, val));
                    }
                }
            }

            ClaimsIdentity identity = new(claims, "jwt", ClaimTypes.Name, ClaimTypes.Role);
            return new ClaimsPrincipal(identity);
        }
        catch
        {
            return null;
        }
    }

    private static byte[] DecodeBase64Url(string input)
    {
        string output = input.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }

        return Convert.FromBase64String(output);
    }
}
