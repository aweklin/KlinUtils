using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Moves between the pages of a long list. Page numbers start at 1.
/// </summary>
public sealed partial class PaginationComponent : ComponentBase
{
    [Parameter]
    public int CurrentPage { get; set; } = 1;

    [Parameter]
    public EventCallback<int> CurrentPageChanged { get; set; }

    [Parameter]
    public int TotalItems { get; set; }

    [Parameter]
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets how many page numbers are shown on each side of the current one.
    /// </summary>
    [Parameter]
    public int SiblingCount { get; set; } = 1;

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public string AriaLabel { get; set; } = "Pagination";

    [Parameter]
    public string PreviousLabel { get; set; } = "Previous page";

    [Parameter]
    public string NextLabel { get; set; } = "Next page";

    [Parameter]
    public string CssClass { get; set; } = "flex flex-wrap items-center gap-1 text-sm";

    public int TotalPages => PageSize <= 0 || TotalItems <= 0 ? 0 : ((TotalItems - 1) / PageSize) + 1;

    private int Page => Math.Clamp(CurrentPage, 1, Math.Max(1, TotalPages));

    public async Task GoToAsync(int page)
    {
        int target = Math.Clamp(page, 1, Math.Max(1, TotalPages));
        if (IsDisabled || target == CurrentPage)
        {
            return;
        }

        CurrentPage = target;
        await CurrentPageChanged.InvokeAsync(target).ConfigureAwait(true);
    }

    private static string ButtonClass(bool isCurrent)
    {
        return "min-w-9 cursor-pointer rounded-md border px-3 py-1.5 disabled:cursor-not-allowed disabled:opacity-50 " +
            (isCurrent ? "border-green-700 bg-green-700 text-white" : "border-gray-300 bg-white text-gray-700 hover:bg-gray-50");
    }

    /// <summary>
    /// Lists the page numbers to show, with <see langword="null"/> where pages are left out.
    /// </summary>
    private IEnumerable<int?> GetPages()
    {
        int previous = 0;
        for (int page = 1; page <= TotalPages; page++)
        {
            if (page != 1 && page != TotalPages && Math.Abs(page - Page) > SiblingCount)
            {
                continue;
            }

            if (page - previous == 2)
            {
                yield return page - 1;
            }
            else if (page - previous > 2)
            {
                yield return null;
            }

            yield return page;
            previous = page;
        }
    }
}