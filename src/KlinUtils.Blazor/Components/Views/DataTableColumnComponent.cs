using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Defines one column of a <see cref="DataTableComponent{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The type of each row. It is taken from the table.</typeparam>
public sealed class DataTableColumnComponent<TItem> : ComponentBase, IDisposable
{
    [Parameter]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the function that reads the column's value from a row. Sorting needs it.
    /// </summary>
    [Parameter]
    public Func<TItem, object?>? Field { get; set; }

    /// <summary>
    /// Gets or sets a .NET format string for the value, such as "N2" or "yyyy-MM-dd".
    /// </summary>
    [Parameter]
    public string? Format { get; set; }

    /// <summary>
    /// Gets or sets custom cell content, shown instead of the formatted value.
    /// </summary>
    [Parameter]
    public RenderFragment<TItem>? ChildContent { get; set; }

    [Parameter]
    public bool IsSortable { get; set; }

    [Parameter]
    public bool IsVisible { get; set; } = true;

    /// <summary>
    /// Gets or sets extra classes for the heading and cells, such as "text-right".
    /// </summary>
    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    internal bool CanSort => IsSortable && Field is not null;

    [CascadingParameter]
    private DataTableComponent<TItem>? Table { get; set; }

    public void Dispose()
    {
        Table?.RemoveColumn(this);
    }

    internal RenderFragment RenderCell(TItem item)
    {
        if (ChildContent is not null)
        {
            return ChildContent(item);
        }

        object? value = Field?.Invoke(item);
        string? text = value is IFormattable formattable
            ? formattable.ToString(Format, CultureInfo.CurrentCulture)
            : value?.ToString();

        return builder => builder.AddContent(0, text);
    }

    protected override void OnInitialized()
    {
        if (Table is null)
        {
            throw new InvalidOperationException("A DataTableColumnComponent must be placed inside the Columns of a DataTableComponent.");
        }

        Table.AddColumn(this);
    }
}