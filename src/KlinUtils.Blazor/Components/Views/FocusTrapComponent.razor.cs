using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Moves keyboard focus into its content, keeps it there while the component is on the page, and puts it back afterwards.
/// </summary>
public sealed partial class FocusTrapComponent : ComponentBase, IAsyncDisposable
{
    private ElementReference _panel;
    private ScriptModule? _script;
    private IJSObjectReference? _trap;
    private bool _isDisposed;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the callback raised when the user presses Escape inside the content.
    /// </summary>
    [Parameter]
    public EventCallback OnEscape { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    public async ValueTask DisposeAsync()
    {
        _isDisposed = true;
        await ReleaseAsync().ConfigureAwait(true);
        if (_script is not null)
        {
            await _script.DisposeAsync().ConfigureAwait(true);
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        try
        {
            _script = new ScriptModule(JSRuntime);
            IJSObjectReference? module = await _script.GetAsync().ConfigureAwait(true);
            if (module is null || _isDisposed)
            {
                await _script.DisposeAsync().ConfigureAwait(true);
                return;
            }

            _trap = await module.InvokeAsync<IJSObjectReference>("trapFocus", _panel).ConfigureAwait(true);
            if (_isDisposed)
            {
                await ReleaseAsync().ConfigureAwait(true);
            }
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone, so there is no focus to manage.
        }
        catch (JSException) when (_isDisposed)
        {
            // The content closed while the script was still loading.
        }
    }

    private async Task ReleaseAsync()
    {
        if (_trap is null)
        {
            return;
        }

        IJSObjectReference trap = _trap;
        _trap = null;
        try
        {
            await trap.InvokeVoidAsync("release").ConfigureAwait(true);
            await trap.DisposeAsync().ConfigureAwait(true);
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone, so there is no focus to restore.
        }
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        return e.Key == "Escape" ? OnEscape.InvokeAsync() : Task.CompletedTask;
    }
}