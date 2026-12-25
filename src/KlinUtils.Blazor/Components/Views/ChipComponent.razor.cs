using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A compact tag. Handle <see cref="OnRemove"/> to show a remove button.
/// </summary>
public sealed partial class ChipComponent : ComponentBase
{
    /// <summary>
    /// Gets or sets the text. It also names the remove button, so set it with <see cref="ChildContent"/> too.
    /// </summary>
    [Parameter]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback OnRemove { get; set; }

    [Parameter]
    public string RemoveLabel { get; set; } = "Remove";

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "inline-flex items-center gap-1 rounded-full bg-gray-100 px-3 py-1 text-sm text-gray-800";

    private Task RemoveAsync()
    {
        return OnRemove.InvokeAsync();
    }
}