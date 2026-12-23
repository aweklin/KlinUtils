using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Picks a start and an end date. Moving one past the other moves both, so the range is never the wrong way round.
/// </summary>
public sealed partial class DateRangeComponent : ComponentBase
{
    [Parameter]
    public DateOnly? StartDate { get; set; }

    [Parameter]
    public EventCallback<DateOnly?> StartDateChanged { get; set; }

    [Parameter]
    public DateOnly? EndDate { get; set; }

    [Parameter]
    public EventCallback<DateOnly?> EndDateChanged { get; set; }

    [Parameter]
    public DateOnly? Min { get; set; }

    [Parameter]
    public DateOnly? Max { get; set; }

    [Parameter]
    public string? Legend { get; set; }

    [Parameter]
    public string StartLabel { get; set; } = "From";

    [Parameter]
    public string EndLabel { get; set; } = "To";

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public bool IsRequired { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "w-full text-left";

    [Parameter]
    public string InputCssClass { get; set; } = "w-full mt-1 px-4 py-2 border rounded focus:ring-green-500 focus:border-green-500";

    private static string? Format(DateOnly? value)
    {
        return value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static bool TryParse(ChangeEventArgs e, out DateOnly? value)
    {
        string? text = e.Value?.ToString();
        bool isDate = DateOnly.TryParse(text, CultureInfo.InvariantCulture, out DateOnly date);
        value = isDate ? date : null;
        return isDate || string.IsNullOrEmpty(text);
    }

    private async Task OnStartChangedAsync(ChangeEventArgs e)
    {
        if (!TryParse(e, out DateOnly? value))
        {
            return;
        }

        bool movesEnd = value > EndDate;
        StartDate = value;
        EndDate = movesEnd ? value : EndDate;
        await StartDateChanged.InvokeAsync(value).ConfigureAwait(true);
        if (movesEnd)
        {
            await EndDateChanged.InvokeAsync(value).ConfigureAwait(true);
        }
    }

    private async Task OnEndChangedAsync(ChangeEventArgs e)
    {
        if (!TryParse(e, out DateOnly? value))
        {
            return;
        }

        bool movesStart = value < StartDate;
        EndDate = value;
        StartDate = movesStart ? value : StartDate;
        await EndDateChanged.InvokeAsync(value).ConfigureAwait(true);
        if (movesStart)
        {
            await StartDateChanged.InvokeAsync(value).ConfigureAwait(true);
        }
    }
}