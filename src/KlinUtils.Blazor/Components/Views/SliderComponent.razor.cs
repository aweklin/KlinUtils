using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Picks a number from a range by dragging. Pass an aria-label, or put it in a form field.
/// </summary>
public sealed partial class SliderComponent : InputComponentBase<double>
{
    [Parameter]
    public double Min { get; set; }

    [Parameter]
    public double Max { get; set; } = 100;

    [Parameter]
    public double Step { get; set; } = 1;

    [Parameter]
    public bool ShowValue { get; set; }

    /// <summary>
    /// Gets or sets a .NET format string for the displayed value, such as "N1" or "P0".
    /// </summary>
    [Parameter]
    public string? ValueFormat { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "w-full";

    private static string Format(double value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private Task OnInputAsync(ChangeEventArgs e)
    {
        // Browsers always submit a plain number, whatever the user's culture.
        return double.TryParse(e.Value?.ToString(), CultureInfo.InvariantCulture, out double value)
            ? SetValue(value)
            : Task.CompletedTask;
    }
}