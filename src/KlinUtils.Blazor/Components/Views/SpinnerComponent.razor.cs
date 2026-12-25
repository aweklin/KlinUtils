using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows that something is loading.
/// </summary>
public sealed partial class SpinnerComponent : ComponentBase
{
    [Parameter]
    public ComponentSize Size { get; set; }

    /// <summary>
    /// Gets or sets the text announced to screen readers, and shown when <see cref="ShowLabel"/> is set.
    /// </summary>
    [Parameter]
    public string Label { get; set; } = "Loading...";

    [Parameter]
    public bool ShowLabel { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "text-green-700";

    private string SizeClass =>
        Size switch
        {
            ComponentSize.Small => "h-4 w-4 border-2",
            ComponentSize.Large => "h-10 w-10 border-4",
            _ => "h-6 w-6 border-2",
        };
}