using System.Text.Json;
using Microsoft.JSInterop;

namespace EventEase.Services;

/// <summary>
/// Reads and writes JSON values in browser session storage through JavaScript interop.
/// </summary>
public class BrowserSessionStorage
{
    private readonly IJSRuntime jsRuntime;

    public BrowserSessionStorage(IJSRuntime jsRuntime)
    {
        this.jsRuntime = jsRuntime;
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var json = await jsRuntime.InvokeAsync<string?>("eventEaseSessionStorage.getItem", key);
            if (string.IsNullOrWhiteSpace(json))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JSException)
        {
            return default;
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value)
    {
        try
        {
            var json = JsonSerializer.Serialize(value);
            await jsRuntime.InvokeVoidAsync("eventEaseSessionStorage.setItem", key, json);
        }
        catch (JSException)
        {
            // Session storage is optional educational state. The in-memory services still work.
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            await jsRuntime.InvokeVoidAsync("eventEaseSessionStorage.removeItem", key);
        }
        catch (JSException)
        {
            // Session storage is optional educational state. The in-memory services still work.
        }
    }
}
