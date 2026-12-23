using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A button that opens a menu of actions or links.
/// </summary>
public sealed partial class DropdownMenuComponent : ComponentBase, IAsyncDisposable
{
    private static readonly string[] MenuKeys = ["ArrowDown", "ArrowUp", "Home", "End"];

    private readonly string _menuId = Aria.NewId("menu");
    private readonly List<DropdownMenuItemComponent> _items = [];
    private ElementReference _trigger;
    private ElementReference _menu;
    private ScriptModule? _script;
    private bool _isOpen;
    private bool _isOpening;
    private int _focusedIndex;

    [Parameter]
    public string Label { get; set; } = "Options";

    /// <summary>
    /// Gets or sets custom content for the button, shown instead of the label.
    /// </summary>
    [Parameter]
    public RenderFragment? TriggerContent { get; set; }

    /// <summary>
    /// Gets or sets the menu items.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public OverlayPlacement Placement { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "inline-flex cursor-pointer items-center rounded-md border border-gray-300 bg-white px-4 py-2 text-sm text-gray-700 hover:bg-gray-50";

    [Parameter]
    public string MenuCssClass { get; set; } = string.Empty;

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    [Inject]
    private IJSRuntime JSRuntime { get; set; } = default!;

    public void Close()
    {
        _isOpen = false;
        InvokeAsync(StateHasChanged);
    }

    public async ValueTask DisposeAsync()
    {
        if (_script is not null)
        {
            await _script.DisposeAsync().ConfigureAwait(true);
        }
    }

    internal void AddItem(DropdownMenuItemComponent item)
    {
        _items.Add(item);
    }

    internal void RemoveItem(DropdownMenuItemComponent item)
    {
        _items.Remove(item);
    }

    internal async Task CloseAndFocusTriggerAsync()
    {
        Close();
        await _trigger.FocusAsync().ConfigureAwait(true);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_isOpening)
        {
            return;
        }

        _isOpening = false;
        await FocusItemAsync(_focusedIndex).ConfigureAwait(true);

        // The arrow keys move between items, so stop them from scrolling the page as well.
        _script ??= new ScriptModule(JSRuntime);
        if (_isOpen)
        {
            await _script.SuppressKeysAsync(_menu, MenuKeys, []).ConfigureAwait(true);
        }
    }

    private Task ToggleAsync()
    {
        if (_isOpen)
        {
            Close();
        }
        else
        {
            Open(0);
        }

        return Task.CompletedTask;
    }

    private void Open(int focusedIndex)
    {
        _isOpen = true;
        _isOpening = true;
        _focusedIndex = focusedIndex;
    }

    private Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (!_isOpen)
        {
            if (e.Key is "ArrowDown" && !IsDisabled)
            {
                Open(0);
            }

            return Task.CompletedTask;
        }

        switch (e.Key)
        {
            case "Escape":
                return CloseAndFocusTriggerAsync();
            case "Tab":
                Close();
                return Task.CompletedTask;
            case "ArrowDown":
                return FocusItemAsync(_focusedIndex + 1);
            case "ArrowUp":
                return FocusItemAsync(_focusedIndex - 1);
            case "Home":
                return FocusItemAsync(0);
            case "End":
                return FocusItemAsync(-1);
            default:
                return Task.CompletedTask;
        }
    }

    private async Task FocusItemAsync(int index)
    {
        List<DropdownMenuItemComponent> items = [.. _items.Where(item => !item.IsDisabled)];
        if (items.Count == 0)
        {
            return;
        }

        _focusedIndex = (index + items.Count) % items.Count;
        await items[_focusedIndex].FocusAsync().ConfigureAwait(true);
    }
}