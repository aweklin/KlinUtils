using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A button that opens a small panel holding any content, such as filters or extra details.
/// </summary>
public sealed partial class PopoverComponent : ComponentBase
{
    private readonly string _panelId = Aria.NewId("popover");
    private ElementReference _trigger;

    [Parameter]
    public bool IsOpen { get; set; }

    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    /// <summary>
    /// Gets or sets the button's text. It also names the panel for screen readers, so set it with <see cref="TriggerContent"/> too.
    /// </summary>
    [Parameter]
    public string Label { get; set; } = "More";

    [Parameter]
    public RenderFragment? TriggerContent { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public OverlayPlacement Placement { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "inline-flex cursor-pointer items-center rounded-md border border-gray-300 bg-white px-4 py-2 text-sm text-gray-700 hover:bg-gray-50";

    [Parameter]
    public string PanelCssClass { get; set; } = "w-72 rounded-md border border-gray-200 bg-white p-4 text-sm text-gray-700 shadow-lg";

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    public Task OpenAsync()
    {
        return InvokeAsync(() => SetOpenAsync(true));
    }

    public Task CloseAsync()
    {
        return InvokeAsync(() => SetOpenAsync(false));
    }

    private Task ToggleAsync()
    {
        return SetOpenAsync(!IsOpen);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (IsOpen && e.Key == "Escape")
        {
            await SetOpenAsync(false).ConfigureAwait(true);
            await _trigger.FocusAsync().ConfigureAwait(true);
        }
    }

    private Task SetOpenAsync(bool isOpen)
    {
        IsOpen = isOpen;
        StateHasChanged();
        return IsOpenChanged.InvokeAsync(isOpen);
    }
}