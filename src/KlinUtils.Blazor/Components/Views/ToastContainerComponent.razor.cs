using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Displays the toasts shown through <see cref="IToastService"/>. Place one in the app's main layout.
/// </summary>
public sealed partial class ToastContainerComponent : ComponentBase, IDisposable
{
    [Parameter]
    public ToastPosition Position { get; set; }

    /// <summary>
    /// Gets or sets how many toasts are on screen at once. Later ones wait for a free place.
    /// </summary>
    [Parameter]
    public int MaxVisible { get; set; } = 5;

    [Parameter]
    public string AriaLabel { get; set; } = "Notifications";

    [Parameter]
    public string DismissLabel { get; set; } = "Dismiss";

    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    [Inject]
    private IToastService ToastService { get; set; } = default!;

    private string PositionClass =>
        Position switch
        {
            ToastPosition.TopLeft => "top-0 left-0",
            ToastPosition.TopCenter => "top-0 left-1/2 -translate-x-1/2",
            ToastPosition.BottomRight => "bottom-0 right-0",
            ToastPosition.BottomLeft => "bottom-0 left-0",
            ToastPosition.BottomCenter => "bottom-0 left-1/2 -translate-x-1/2",
            _ => "top-0 right-0",
        };

    public void Dispose()
    {
        ToastService.Changed -= OnToastsChanged;
    }

    protected override void OnInitialized()
    {
        ToastService.Changed += OnToastsChanged;
    }

    private void OnToastsChanged(object? sender, EventArgs e)
    {
        _ = InvokeAsync(StateHasChanged);
    }

    private void Dismiss(ToastMessage toast)
    {
        ToastService.Dismiss(toast.Id);
    }
}