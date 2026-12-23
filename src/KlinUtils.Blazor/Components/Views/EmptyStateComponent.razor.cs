using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Explains why a list or page is empty, and what to do next.
/// </summary>
public sealed partial class EmptyStateComponent : ComponentBase
{
    [Parameter]
    public string Title { get; set; } = "Nothing here yet";

    [Parameter]
    public string? Description { get; set; }

    [Parameter]
    public RenderFragment? IconContent { get; set; }

    /// <summary>
    /// Gets or sets content under the text, such as a button.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "flex flex-col items-center justify-center px-4 py-12 text-center";
}