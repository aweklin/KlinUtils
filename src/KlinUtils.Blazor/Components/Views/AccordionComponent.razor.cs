using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A list of sections that expand and collapse.
/// </summary>
public sealed partial class AccordionComponent : ComponentBase
{
    private readonly List<AccordionItemComponent> _items = [];

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether several sections can be open at once. By default, opening one closes the others.
    /// </summary>
    [Parameter]
    public bool AllowMultiple { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "w-full divide-y divide-gray-200 rounded-md border border-gray-200";

    internal void AddItem(AccordionItemComponent item)
    {
        _items.Add(item);
    }

    internal void RemoveItem(AccordionItemComponent item)
    {
        _items.Remove(item);
    }

    internal async Task CollapseOthersAsync(AccordionItemComponent expanded)
    {
        if (AllowMultiple)
        {
            return;
        }

        foreach (AccordionItemComponent item in _items.Where(item => item != expanded && item.IsExpanded).ToList())
        {
            await item.SetExpandedAsync(false).ConfigureAwait(true);
        }
    }
}