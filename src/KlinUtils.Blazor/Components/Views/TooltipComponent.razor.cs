using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows a short hint when its content is hovered or focused.
/// </summary>
public sealed partial class TooltipComponent : ComponentBase
{
    private readonly string _id = Aria.NewId("tooltip");

    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public TooltipPlacement Placement { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    private string PlacementClass =>
        Placement switch
        {
            TooltipPlacement.Bottom => "top-full left-1/2 mt-2 -translate-x-1/2",
            TooltipPlacement.Left => "right-full top-1/2 mr-2 -translate-y-1/2",
            TooltipPlacement.Right => "left-full top-1/2 ml-2 -translate-y-1/2",
            _ => "bottom-full left-1/2 mb-2 -translate-x-1/2",
        };
}