using System.Globalization;

using KlinUtils.Common.Enums;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows how much of a task is done.
/// </summary>
public sealed partial class ProgressBarComponent : ComponentBase
{
    /// <summary>
    /// Gets or sets the progress so far. Leave it empty while the total is unknown to show a pulsing bar.
    /// </summary>
    [Parameter]
    public double? Value { get; set; }

    [Parameter]
    public double Max { get; set; } = 100;

    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public bool ShowPercentage { get; set; }

    [Parameter]
    public AlertType Type { get; set; } = AlertType.Success;

    [Parameter]
    public string CssClass { get; set; } = "w-full";

    private double? Percentage => Value is { } value && Max > 0 ? Math.Clamp(value / Max * 100, 0, 100) : null;

    private string? AriaValue => Percentage?.ToString("0", CultureInfo.InvariantCulture);

    private string PercentageText => string.Create(CultureInfo.CurrentCulture, $"{Percentage:0}%");

    private string? WidthStyle =>
        Percentage is { } percentage ? string.Create(CultureInfo.InvariantCulture, $"width: {percentage:0.##}%") : null;
}