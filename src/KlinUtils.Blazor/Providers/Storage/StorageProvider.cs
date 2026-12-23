using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Providers.Storage;

[SuppressMessage(
    "Usage",
    "BL0016:JS interop calls should be guarded",
    Justification = "Interop failures are deliberately passed on, so the caller decides how to handle them.")]
internal sealed class StorageProvider(
  IJSRuntime jsRuntime) : IStorageProvider
{
  private readonly IJSRuntime _jsRuntime =
    jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));

  public async ValueTask DeleteAsync(string key)
  {
    await _jsRuntime
      .InvokeVoidAsync("sessionStorage.removeItem", key)
      .ConfigureAwait(false);
  }

  public async ValueTask<T?> GetAsync<T>(string key)
  {
    string? value = await _jsRuntime
      .InvokeAsync<string?>("sessionStorage.getItem", key)
      .ConfigureAwait(false);

    return value is null ? default : JsonSerializer.Deserialize<T>(value);
  }

  public async ValueTask SetAsync<T>(string key, T value)
  {
    ArgumentNullException.ThrowIfNull(value);

    string serializedValue = JsonSerializer.Serialize(value);
    await _jsRuntime
      .InvokeVoidAsync("sessionStorage.setItem", key, serializedValue)
      .ConfigureAwait(false);
  }
}