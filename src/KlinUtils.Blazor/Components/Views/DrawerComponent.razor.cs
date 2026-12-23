using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A panel that slides over the page from one edge of the screen.
/// </summary>
public sealed partial class DrawerComponent : ComponentBase
{
    private readonly string _titleId = Aria.NewId("drawer-title");

    [Parameter]
    public bool IsOpen { get; set; }

    [Parameter]
    public EventCallback<bool> IsOpenChanged { get; set; }

    [Parameter]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public DrawerSide Side { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? FooterContent { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether clicking outside the drawer closes it.
    /// </summary>
    [Parameter]
    public bool CloseOnBackdropClick { get; set; } = true;

    [Parameter]
    public string CloseLabel { get; set; } = "Close";

    /// <summary>
    /// Gets or sets extra classes for the panel, such as a different width.
    /// </summary>
    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    private string SideClass =>
        Side switch
        {
            DrawerSide.Left => "inset-y-0 left-0 w-full max-w-sm",
            DrawerSide.Top => "inset-x-0 top-0 max-h-[80vh]",
            DrawerSide.Bottom => "inset-x-0 bottom-0 max-h-[80vh]",
            _ => "inset-y-0 right-0 w-full max-w-sm",
        };

    public Task OpenAsync()
    {
        return InvokeAsync(() => SetOpenAsync(true));
    }

    public Task CloseAsync()
    {
        return InvokeAsync(() => SetOpenAsync(false));
    }

    private Task OnBackdropClickAsync()
    {
        return CloseOnBackdropClick ? CloseAsync() : Task.CompletedTask;
    }

    private Task SetOpenAsync(bool isOpen)
    {
        IsOpen = isOpen;
        StateHasChanged();
        return IsOpenChanged.InvokeAsync(isOpen);
    }
}