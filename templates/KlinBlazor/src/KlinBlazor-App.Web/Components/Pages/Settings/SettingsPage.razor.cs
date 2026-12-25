using KlinBlazor_App.Web.Common;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Providers.Storage;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Settings;

public sealed partial class SettingsPage : ComponentBase
{
    private const string NotificationsKey = "notification-settings";

    private readonly SelectItem[] _themes = [new("system", "Same as this device"), new("light", "Light"), new("dark", "Dark")];
    private NotificationSettings _notifications = new();
    private string _theme = "system";
    private string? _tab = "appearance";

    [Inject]
    private IStorageProvider Storage { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    [Inject]
    private BrowserScripts Scripts { get; set; } = null!;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            // Both live in the browser, so they can only be read once the page is there.
            _theme = await Scripts.GetThemeAsync();
            _notifications = await Storage.GetAsync<NotificationSettings>(NotificationsKey) ?? _notifications;
            StateHasChanged();
        }
    }

    private async Task SetThemeAsync(string theme)
    {
        _theme = theme;
        await Scripts.SetThemeAsync(theme);
    }

    private async Task SaveNotificationsAsync()
    {
        await Storage.SetAsync(NotificationsKey, _notifications);
        Toasts.ShowSuccess("Your notification settings were saved.");
    }
}