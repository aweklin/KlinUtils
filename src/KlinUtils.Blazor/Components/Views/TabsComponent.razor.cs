using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Splits content into tabs. Only the active tab's content is rendered.
/// </summary>
public sealed partial class TabsComponent : ComponentBase, IAsyncDisposable
{
    private static readonly string[] TabKeys = ["ArrowLeft", "ArrowRight", "Home", "End"];

    private readonly List<TabComponent> _tabs = [];
    private ElementReference _tabList;
    private ScriptModule? _script;

    /// <summary>
    /// Gets or sets the key of the active tab. The first enabled tab is used when it is empty or unknown.
    /// </summary>
    [Parameter]
    public string? ActiveKey { get; set; }

    [Parameter]
    public EventCallback<string?> ActiveKeyChanged { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string AriaLabel { get; set; } = "Tabs";

    [Parameter]
    public string CssClass { get; set; } = "w-full";

    [Parameter]
    public string PanelCssClass { get; set; } = "py-4";

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    private TabComponent? ActiveTab =>
        _tabs.Find(tab => !tab.IsDisabled && string.Equals(tab.Key, ActiveKey, StringComparison.Ordinal)) ??
        _tabs.Find(tab => !tab.IsDisabled);

    public async ValueTask DisposeAsync()
    {
        if (_script is not null)
        {
            await _script.DisposeAsync().ConfigureAwait(true);
        }
    }

    internal void AddTab(TabComponent tab)
    {
        _tabs.Add(tab);
        StateHasChanged();
    }

    internal void RemoveTab(TabComponent tab)
    {
        _tabs.Remove(tab);
        InvokeAsync(StateHasChanged);
    }

    internal bool IsActive(TabComponent tab)
    {
        return ReferenceEquals(ActiveTab, tab);
    }

    internal async Task ActivateAsync(TabComponent tab)
    {
        if (IsActive(tab))
        {
            return;
        }

        ActiveKey = tab.Key;
        StateHasChanged();
        _tabs.ForEach(other => other.Refresh());
        await ActiveKeyChanged.InvokeAsync(ActiveKey).ConfigureAwait(true);
    }

    protected override void OnParametersSet()
    {
        _tabs.ForEach(tab => tab.Refresh());
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _script = new ScriptModule(JSRuntime);
            await _script.SuppressKeysAsync(_tabList, TabKeys, []).ConfigureAwait(true);
        }
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        List<TabComponent> tabs = _tabs.FindAll(tab => !tab.IsDisabled);
        if (tabs.Count == 0)
        {
            return;
        }

        int current = tabs.FindIndex(IsActive);
        int? next = e.Key switch
        {
            "ArrowRight" => (current + 1) % tabs.Count,
            "ArrowLeft" => (current - 1 + tabs.Count) % tabs.Count,
            "Home" => 0,
            "End" => tabs.Count - 1,
            _ => null,
        };

        if (next is { } index)
        {
            await ActivateAsync(tabs[index]).ConfigureAwait(true);
            await tabs[index].FocusAsync().ConfigureAwait(true);
        }
    }
}