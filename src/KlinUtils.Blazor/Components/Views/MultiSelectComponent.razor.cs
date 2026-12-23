using System.Globalization;

using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Lets the user tick several options in a drop-down list.
/// </summary>
/// <typeparam name="T">The type of each value, such as a string, number or enum.</typeparam>
public sealed partial class MultiSelectComponent<T> : InputComponentBase<IReadOnlyList<T>>
{
    private readonly string _panelId = Aria.NewId("multi-select");
    private ElementReference _trigger;
    private string _filter = string.Empty;
    private bool _isOpen;

    [Parameter]
    public IEnumerable<SelectItem> Items { get; set; } = [];

    [Parameter]
    public string Placeholder { get; set; } = "Select options";

    /// <summary>
    /// Gets or sets how many names the closed box lists before it shows a count instead.
    /// </summary>
    [Parameter]
    public int MaxNames { get; set; } = 3;

    /// <summary>
    /// Gets or sets the text shown when more than <see cref="MaxNames"/> options are selected. {0} is the count.
    /// </summary>
    [Parameter]
    public string CountText { get; set; } = "{0} selected";

    [Parameter]
    public bool IsFilterable { get; set; }

    [Parameter]
    public string FilterPlaceholder { get; set; } = "Filter options";

    [Parameter]
    public string CssClass { get; set; } = "flex w-full mt-1 cursor-pointer items-center justify-between rounded border bg-white px-4 py-2 text-left disabled:cursor-not-allowed disabled:opacity-50";

    private List<SelectItem> SelectedItems => [.. Items.Where(IsSelected)];

    private string Summary
    {
        get
        {
            List<SelectItem> selected = SelectedItems;
            return selected.Count == 0
                ? Placeholder
                : selected.Count > MaxNames
                    ? string.Format(CultureInfo.CurrentCulture, CountText, selected.Count)
                    : string.Join(", ", selected.Select(item => item.Text));
        }
    }

    private IEnumerable<SelectItem> FilteredItems =>
        string.IsNullOrWhiteSpace(_filter)
            ? Items
            : Items.Where(item => item.Text.Contains(_filter.Trim(), StringComparison.CurrentCultureIgnoreCase));

    private bool IsSelected(SelectItem item)
    {
        return Value?.Any(value => OptionConverter.Matches(value, item.Value)) == true;
    }

    private Task ToggleItemAsync(SelectItem item)
    {
        IReadOnlyList<T> current = Value ?? [];
        if (IsSelected(item))
        {
            return SetValue([.. current.Where(value => !OptionConverter.Matches(value, item.Value))]);
        }

        return OptionConverter.TryParse(item.Value, out T added) ? SetValue([.. current, added]) : Task.CompletedTask;
    }

    private void Toggle()
    {
        _isOpen = !_isOpen;
        _filter = string.Empty;
    }

    private void Close()
    {
        _isOpen = false;
        _filter = string.Empty;
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (_isOpen && e.Key == "Escape")
        {
            Close();
            await _trigger.FocusAsync().ConfigureAwait(true);
        }
    }
}