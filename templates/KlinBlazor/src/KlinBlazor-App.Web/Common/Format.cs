using System.Globalization;

using KlinBlazor_App.Web.Data;

using KlinUtils.Common.Enums;

namespace KlinBlazor_App.Web.Common;

/// <summary>
/// How amounts, dates and statuses look across the app. Change the currency here.
/// </summary>
public static class Format
{
    private const string CurrencySymbol = "₦";

    public static string Money(decimal amount)
    {
        return CurrencySymbol + amount.ToString("N0", CultureInfo.CurrentCulture);
    }

    public static string ShortMoney(decimal amount)
    {
        return amount switch
        {
            >= 1_000_000 => CurrencySymbol + (amount / 1_000_000).ToString("0.#", CultureInfo.CurrentCulture) + "M",
            >= 1_000 => CurrencySymbol + (amount / 1_000).ToString("0.#", CultureInfo.CurrentCulture) + "K",
            _ => Money(amount),
        };
    }

    public static string Date(DateOnly date)
    {
        return date.ToString("d MMM yyyy", CultureInfo.CurrentCulture);
    }

    public static AlertType Tone(OrderStatus status)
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

    public static AlertType Tone(CustomerStatus status)
    {
        return status switch
        {
            CustomerStatus.Active => AlertType.Success,
            CustomerStatus.Prospect => AlertType.Info,
            _ => AlertType.None,
        };
    }
}