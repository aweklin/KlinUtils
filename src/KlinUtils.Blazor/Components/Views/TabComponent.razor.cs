using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One tab inside a <see cref="TabsComponent"/>.
/// </summary>
public sealed partial class TabComponent : ComponentBase, IDisposable
{
    private readonly string _id = Aria.NewId("tab");
    private ElementReference _button;

    /// <summary>
    /// Gets or sets the value that identifies this tab in <see cref="TabsComponent.ActiveKey"/>. Defaults to the title.
    /// </summary>
    [Parameter]
    public string? Key { get; set; }

    [Parameter]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets custom content for the tab's button, shown instead of the title.
    /// </summary>
    [Parameter]
    public RenderFragment? TitleContent { get; set; }

    /// <summary>
    /// Gets or sets the content shown while the tab is active.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    internal string TabId => _id;

    internal string PanelId => $"{_id}-panel";

    [CascadingParameter]
    private TabsComponent Tabs { get; set; } = default!;

    private bool IsActive => Tabs.IsActive(this);

    public void Dispose()
    {
        Tabs?.RemoveTab(this);
    }

    internal void Refresh()
    {
        StateHasChanged();
    }

    internal ValueTask FocusAsync()
    {
        return _button.FocusAsync();
    }

    protected override void OnInitialized()
    {
        if (Tabs is null)
        {
            throw new InvalidOperationException("A TabComponent must be placed inside a TabsComponent.");
        }

        Key ??= Title;
        Tabs.AddTab(this);
    }

    private Task ActivateAsync()
    {
        return Tabs.ActivateAsync(this);
    }
}