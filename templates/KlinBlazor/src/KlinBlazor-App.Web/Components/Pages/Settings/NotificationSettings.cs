namespace KlinBlazor_App.Web.Components.Pages.Settings;

public sealed class NotificationSettings
{
    public bool NewOrders { get; set; } = true;

    public bool LatePayments { get; set; } = true;

    public bool WeeklySummary { get; set; }

    public TimeOnly? SendAt { get; set; } = new TimeOnly(9, 0);
}