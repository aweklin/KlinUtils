using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Lists events in order along a vertical line.
/// </summary>
public sealed partial class TimelineComponent : ComponentBase
{
    [Parameter]
    public IEnumerable<TimelineItem> Items { get; set; } = [];

    /// <summary>
    /// Gets or sets a template that replaces the default content of each event.
    /// </summary>
    [Parameter]
    public RenderFragment<TimelineItem>? ItemTemplate { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "ml-2 border-l border-gray-200 text-left";
}