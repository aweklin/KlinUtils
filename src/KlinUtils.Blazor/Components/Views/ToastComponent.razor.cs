using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One toast. The toast container renders these for you, so you rarely need it directly.
/// </summary>
public sealed partial class ToastComponent : ComponentBase, IDisposable
{
    private CancellationTokenSource? _countdown;

    [Parameter]
    [EditorRequired]
    public ToastMessage Toast { get; set; } = default!;

    [Parameter]
    public string DismissLabel { get; set; } = "Dismiss";

    /// <summary>
    /// Gets or sets the callback raised when the time runs out or the user dismisses the toast.
    /// </summary>
    [Parameter]
    public EventCallback<ToastMessage> OnDismissed { get; set; }

    public void Dispose()
    {
        Pause();
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            Resume();
        }
    }

    private void Pause()
    {
        _countdown?.Cancel();
        _countdown?.Dispose();
        _countdown = null;
    }

    private void Resume()
    {
        Pause();
        if (Toast.Duration > TimeSpan.Zero)
        {
            _countdown = new CancellationTokenSource();
            _ = CountDownAsync(_countdown.Token);
        }
    }

    private async Task CountDownAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(Toast.Duration, cancellationToken).ConfigureAwait(false);
            await InvokeAsync(DismissAsync).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // The countdown was paused, or the toast was removed.
        }
    }

    private Task DismissAsync()
    {
        return OnDismissed.InvokeAsync(Toast);
    }
}