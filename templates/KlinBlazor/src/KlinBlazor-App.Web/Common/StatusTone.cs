using KlinBlazor_App.Web.Data;

using KlinUtils.Common.Enums;

namespace KlinBlazor_App.Web.Common;

/// <summary>
/// The colour each status has in badges and timelines.
/// </summary>
public static class StatusTone
{
    public static AlertType For(OrderStatus status)
    {
        return status switch
        {
            OrderStatus.Delivered => AlertType.Success,
            OrderStatus.Shipped => AlertType.Info,
            OrderStatus.Pending => AlertType.Warning,
            OrderStatus.Cancelled => AlertType.Error,
            _ => AlertType.None,
        };
    }

    public static AlertType For(CustomerStatus status)
    {
        return status switch
        {
            CustomerStatus.Active => AlertType.Success,
            CustomerStatus.Prospect => AlertType.Info,
            _ => AlertType.None,
        };
    }
}