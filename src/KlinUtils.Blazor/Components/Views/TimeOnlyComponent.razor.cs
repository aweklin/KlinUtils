using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Picks a time of day. The value is empty when the field is cleared.
/// </summary>
public sealed partial class TimeOnlyComponent : InputComponentBase<TimeOnly?>
{
    /// <summary>
    /// Gets or sets the earliest time. The browser checks it when a form is submitted; validate it in your own code too.
    /// </summary>
    [Parameter]
    public TimeOnly? Min { get; set; }

    [Parameter]
    public TimeOnly? Max { get; set; }

    /// <summary>
    /// Gets or sets the interval between times, in seconds. Below 60, the field also shows seconds.
    /// </summary>
    [Parameter]
    public int StepSeconds { get; set; } = 60;

    [Parameter]
    public string CssClass { get; set; } = "w-full mt-1 px-4 py-2 border rounded focus:ring-green-500 focus:border-green-500";

    private string? Format(TimeOnly? value)
    {
        return value?.ToString(StepSeconds < 60 ? "HH:mm:ss" : "HH:mm", CultureInfo.InvariantCulture);
    }

    private Task OnChangeAsync(ChangeEventArgs e)
    {
        string? text = e.Value?.ToString();
        if (string.IsNullOrEmpty(text))
        {
            return SetValue(null);
        }

        return TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out TimeOnly value) ? SetValue(value) : Task.CompletedTask;
    }
}