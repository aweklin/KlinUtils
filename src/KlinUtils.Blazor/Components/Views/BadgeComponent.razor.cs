using KlinUtils.Blazor.Internal;
using KlinUtils.Common.Enums;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A small label for a status or a count.
/// </summary>
public sealed partial class BadgeComponent : ComponentBase
{
    [Parameter]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public AlertType Type { get; set; }

    [Parameter]
    public bool IsPill { get; set; }

    /// <summary>
    /// Gets or sets classes that replace the colours chosen by <see cref="Type"/>.
    /// </summary>
    [Parameter]
    public string? CssClass { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ColorClass => CssClass ?? AlertStyles.Soft(Type);
}