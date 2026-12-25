using System.Globalization;

namespace KlinBlazor_App.Web.Common;

/// <summary>
/// How amounts and dates look across the app. Change the currency here.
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
}