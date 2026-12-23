using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One section of an <see cref="AccordionComponent"/>. It also works on its own.
/// </summary>
public sealed partial class AccordionItemComponent : ComponentBase, IDisposable
{
    private readonly string _buttonId = Aria.NewId("accordion");
    private readonly string _panelId = Aria.NewId("accordion-panel");

    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? TitleContent { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public bool IsExpanded { get; set; }

    [Parameter]
    public EventCallback<bool> IsExpandedChanged { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [CascadingParameter]
    private AccordionComponent? Accordion { get; set; }

    public async Task ToggleAsync()
    {
        await SetExpandedAsync(!IsExpanded).ConfigureAwait(true);
        if (IsExpanded && Accordion is not null)
        {
            await Accordion.CollapseOthersAsync(this).ConfigureAwait(true);
        }
    }

    public void Dispose()
    {
        Accordion?.RemoveItem(this);
    }

    internal Task SetExpandedAsync(bool isExpanded)
    {
        IsExpanded = isExpanded;
        StateHasChanged();
        return IsExpandedChanged.InvokeAsync(isExpanded);
    }

    protected override void OnInitialized()
    {
        Accordion?.AddItem(this);
    }
}