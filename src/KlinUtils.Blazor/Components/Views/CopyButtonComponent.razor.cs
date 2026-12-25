using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Copies text to the clipboard. Browsers only allow this on HTTPS pages and on localhost.
/// </summary>
public sealed partial class CopyButtonComponent : ComponentBase, IDisposable
{
    private static readonly TimeSpan ConfirmationTime = TimeSpan.FromSeconds(2);

    private readonly CancellationTokenSource _disposal = new();
    private bool _isCopied;

    /// <summary>
    /// Gets or sets the text to copy.
    /// </summary>
    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public string Label { get; set; } = "Copy";

    [Parameter]
    public string CopiedLabel { get; set; } = "Copied";

    [Parameter]
    public bool IsDisabled { get; set; }

    /// <summary>
    /// Gets or sets the callback raised after copying. The value is <see langword="false"/> if the browser refused.
    /// </summary>
    [Parameter]
    public EventCallback<bool> OnCopied { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "inline-flex cursor-pointer items-center rounded-md border border-gray-300 bg-white px-3 py-1.5 text-sm text-gray-700 hover:bg-gray-50";

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    public void Dispose()
    {
        _disposal.Cancel();
        _disposal.Dispose();
    }

    private async Task CopyAsync()
    {
        try
        {
            await JSRuntime.InvokeVoidAsync("navigator.clipboard.writeText", Text).ConfigureAwait(true);
        }
        catch (JSException)
        {
            await OnCopied.InvokeAsync(false).ConfigureAwait(true);
            return;
        }

        _isCopied = true;
        await OnCopied.InvokeAsync(true).ConfigureAwait(true);
        _ = ResetAsync(_disposal.Token);
    }

    private async Task ResetAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(ConfirmationTime, cancellationToken).ConfigureAwait(true);
            _isCopied = false;
            await InvokeAsync(StateHasChanged).ConfigureAwait(true);
        }
        catch (OperationCanceledException)
        {
            // The button left the page.
        }
    }
}