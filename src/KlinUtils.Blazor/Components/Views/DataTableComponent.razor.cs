using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows a list of items as a table, with optional sorting and paging in memory.
/// </summary>
/// <typeparam name="TItem">The type of each row.</typeparam>
public sealed partial class DataTableComponent<TItem> : ComponentBase
{
    private readonly List<DataTableColumnComponent<TItem>> _columns = [];
    private DataTableColumnComponent<TItem>? _sortColumn;
    private bool _isDescending;

    [Parameter]
    public IReadOnlyList<TItem> Items { get; set; } = [];

    /// <summary>
    /// Gets or sets the column definitions.
    /// </summary>
    [Parameter]
    public RenderFragment? Columns { get; set; }

    [Parameter]
    public string? Caption { get; set; }

    /// <summary>
    /// Gets or sets how many rows are on a page. Zero shows them all.
    /// </summary>
    [Parameter]
    public int PageSize { get; set; }

    [Parameter]
    public int CurrentPage { get; set; } = 1;

    [Parameter]
    public EventCallback<int> CurrentPageChanged { get; set; }

    [Parameter]
    public bool IsLoading { get; set; }

    [Parameter]
    public RenderFragment? LoadingContent { get; set; }

    [Parameter]
    public string EmptyText { get; set; } = "No records found.";

    [Parameter]
    public RenderFragment? EmptyContent { get; set; }

    [Parameter]
    public EventCallback<TItem> OnRowClick { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "w-full overflow-x-auto rounded-md border border-gray-200 bg-white";

    private IEnumerable<DataTableColumnComponent<TItem>> VisibleColumns => _columns.Where(column => column.IsVisible);

    private int ColumnSpan => Math.Max(1, VisibleColumns.Count());

    internal void AddColumn(DataTableColumnComponent<TItem> column)
    {
        _columns.Add(column);
        StateHasChanged();
    }

    internal void RemoveColumn(DataTableColumnComponent<TItem> column)
    {
        _columns.Remove(column);
        if (_sortColumn == column)
        {
            _sortColumn = null;
        }

        InvokeAsync(StateHasChanged);
    }

    private void SortBy(DataTableColumnComponent<TItem> column)
    {
        _isDescending = _sortColumn == column && !_isDescending;
        _sortColumn = column;
        StateHasChanged();
    }

    private string? AriaSort(DataTableColumnComponent<TItem> column)
    {
        return !column.CanSort ? null : _sortColumn != column ? "none" : _isDescending ? "descending" : "ascending";
    }

    private string SortIcon(DataTableColumnComponent<TItem> column)
    {
        return _sortColumn != column ? "↕" : _isDescending ? "↓" : "↑";
    }

    private IEnumerable<TItem> GetVisibleItems()
    {
        IEnumerable<TItem> items = Items;
        if (_sortColumn?.Field is { } field)
        {
            items = _isDescending ? items.OrderByDescending(field) : items.OrderBy(field);
        }

        if (PageSize <= 0)
        {
            return items;
        }

        int lastPage = Math.Max(1, ((Items.Count - 1) / PageSize) + 1);
        return items.Skip((Math.Clamp(CurrentPage, 1, lastPage) - 1) * PageSize).Take(PageSize);
    }

    private Task GoToPageAsync(int page)
    {
        CurrentPage = page;
        return CurrentPageChanged.InvokeAsync(page);
    }

    private Task OnRowKeyDownAsync(KeyboardEventArgs e, TItem item)
    {
        return e.Key == "Enter" ? OnRowClick.InvokeAsync(item) : Task.CompletedTask;
    }
}