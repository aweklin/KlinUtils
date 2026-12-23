using System.Diagnostics.CodeAnalysis;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// An action or link inside a <see cref="DropdownMenuComponent"/>.
/// </summary>
public sealed partial class DropdownMenuItemComponent : ComponentBase, IDisposable
{
    private ElementReference _element;

    [Parameter]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets custom content shown instead of the label.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// Gets or sets the address to go to. Leave it empty for an item that only raises <see cref="OnClick"/>.
    /// </summary>
    [Parameter]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Holds relative app links written in markup.")]
    public string? Href { get; set; }

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the item is shown in red, for actions that lose data.
    /// </summary>
    [Parameter]
    public bool IsDestructive { get; set; }

    [CascadingParameter]
    private DropdownMenuComponent? Menu { get; set; }

    private string ItemClass =>
        "block w-full cursor-pointer px-4 py-2 text-left text-sm hover:bg-gray-100 focus:bg-gray-100 focus:outline-none disabled:cursor-not-allowed disabled:opacity-50 " +
        (IsDestructive ? "text-red-700" : "text-gray-700");

    public ValueTask FocusAsync()
    {
        return _element.FocusAsync();
    }

    public void Dispose()
    {
        Menu?.RemoveItem(this);
    }

    protected override void OnInitialized()
    {
        Menu?.AddItem(this);
    }

    private async Task ClickAsync()
    {
        if (Menu is not null)
        {
            await Menu.CloseAndFocusTriggerAsync().ConfigureAwait(true);
        }

        await OnClick.InvokeAsync().ConfigureAwait(true);
    }
}