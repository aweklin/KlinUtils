using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A search box that waits for a pause in typing before it updates its value.
/// </summary>
public sealed partial class SearchFieldComponent : InputComponentBase<string>
{
    private CancellationTokenSource? _pending;
    private string? _pendingText;

    [Parameter]
    public string Placeholder { get; set; } = "Search";

    /// <summary>
    /// Gets or sets how long to wait after the last keystroke, in milliseconds. Pressing Enter updates the value at once.
    /// </summary>
    [Parameter]
    public int DebounceMilliseconds { get; set; } = 300;

    [Parameter]
    public string ClearLabel { get; set; } = "Clear search";

    [Parameter]
    public string CssClass { get; set; } = "w-full mt-1 py-2 pl-4 pr-10 border rounded focus:ring-green-500 focus:border-green-500 [&::-webkit-search-cancel-button]:hidden";

    private string? Text => _pendingText ?? Value;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CancelPending();
        }

        base.Dispose(disposing);
    }

    private async Task OnInputAsync(ChangeEventArgs e)
    {
        CancelPending();
        _pendingText = e.Value?.ToString() ?? string.Empty;
        _pending = new CancellationTokenSource();
        CancellationToken cancellationToken = _pending.Token;
        try
        {
            await Task.Delay(DebounceMilliseconds, cancellationToken).ConfigureAwait(true);
            await CommitAsync().ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            // The user is still typing.
        }
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        return e.Key == "Enter" && _pendingText is not null ? CommitAsync() : Task.CompletedTask;
    }

    private Task ClearAsync()
    {
        _pendingText = string.Empty;
        return CommitAsync();
    }

    private Task CommitAsync()
    {
        CancelPending();
        string text = _pendingText ?? string.Empty;
        _pendingText = null;
        return SetValue(text);
    }

    private void CancelPending()
    {
        _pending?.Cancel();
        _pending?.Dispose();
        _pending = null;
    }
}