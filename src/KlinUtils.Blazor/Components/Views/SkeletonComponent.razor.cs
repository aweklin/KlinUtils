using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A grey placeholder that holds the space of content that is still loading.
/// </summary>
public sealed partial class SkeletonComponent : ComponentBase
{
    [Parameter]
    public int Lines { get; set; } = 3;

    [Parameter]
    public bool IsCircle { get; set; }

    [Parameter]
    public string CssClass { get; set; } = string.Empty;
}