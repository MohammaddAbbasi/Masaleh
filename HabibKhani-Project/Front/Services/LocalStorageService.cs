using System.Text.Json;
using Microsoft.JSInterop;

namespace Front.Services;

public class LocalStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IJSRuntime _js;

    public LocalStorageService(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<string?> GetStringAsync(string key)
    {
        try
        {
            return await _js.InvokeAsync<string?>("masalehStorage.get", key);
        }
        catch
        {
            return null;
        }
    }

    public async Task SetStringAsync(string key, string value)
    {
        try
        {
            await _js.InvokeVoidAsync("masalehStorage.set", key, value);
        }
        catch
        {
            // Ignore storage quota/privacy mode failures
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await _js.InvokeVoidAsync("masalehStorage.remove", key);
        }
        catch
        {
            // Ignore storage failures
        }
    }

    public async Task<T?> GetJsonAsync<T>(string key)
    {
        string? raw = await GetStringAsync(key);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(raw, JsonOptions);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public Task SetJsonAsync<T>(string key, T value)
    {
        string json = JsonSerializer.Serialize(value, JsonOptions);
        return SetStringAsync(key, json);
    }
}
