using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Internal;

/// <summary>
/// Loads the library's script on first use and releases it safely.
/// </summary>
internal sealed class ScriptModule(IJSRuntime jsRuntime) : IAsyncDisposable
{
    public const string Path = "./_content/KlinUtils.Blazor/klinutils.js";

    private IJSObjectReference? _module;

    /// <summary>
    /// Loads the script.
    /// </summary>
    /// <returns>The script, or <see langword="null"/> when the browser has already gone.</returns>
    public async ValueTask<IJSObjectReference?> GetAsync()
    {
        try
        {
            return _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", Path).ConfigureAwait(true);
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
    }

    /// <summary>
    /// Stops the browser's own action for keys that a component handles itself.
    /// </summary>
    /// <param name="element">Specifies the element to listen on.</param>
    /// <param name="always">Specifies keys that are always stopped.</param>
    /// <param name="whenExpanded">Specifies keys that are only stopped while the element is marked as expanded.</param>
    /// <returns>A task that completes once the listener is attached.</returns>
    public async ValueTask SuppressKeysAsync(ElementReference element, string[] always, string[] whenExpanded)
    {
        try
        {
            IJSObjectReference? module = await GetAsync().ConfigureAwait(true);
            if (module is not null)
            {
                await module.InvokeVoidAsync("suppressKeys", element, always, whenExpanded).ConfigureAwait(true);
            }
        }
        catch (JSException)
        {
            // The element closed first. The component still works; the browser may just scroll as well.
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await _module.DisposeAsync().ConfigureAwait(true);
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone, and its script with it.
        }
    }
}