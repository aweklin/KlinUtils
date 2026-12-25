using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A line between sections, with optional text in the middle.
/// </summary>
public sealed partial class DividerComponent : ComponentBase
{
    [Parameter]
    public string? Label { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the line is vertical. Its parent must be a flex row. The label is not shown.
    /// </summary>
    [Parameter]
    public bool IsVertical { get; set; }

    [Parameter]
    public string CssClass { get; set; } = string.Empty;
}