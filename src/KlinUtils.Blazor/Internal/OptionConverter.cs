using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Internal;

/// <summary>
/// Converts between typed values and the text of an option, using the same rules as the select component.
/// </summary>
internal static class OptionConverter
{
    public static string? Format<T>(T value)
    {
        return value switch
        {
            null => null,
            bool flag => flag ? "true" : "false",
            _ => BindConverter.FormatValue(value, CultureInfo.CurrentCulture)?.ToString(),
        };
    }

    public static bool TryParse<T>(string? text, out T value)
    {
        if (BindConverter.TryConvertTo(text, CultureInfo.CurrentCulture, out T? parsed))
        {
            value = parsed!;
            return true;
        }

        value = default!;
        return false;
    }

    public static bool Matches<T>(T value, string option)
    {
        return string.Equals(Format(value), option, StringComparison.OrdinalIgnoreCase);
    }
}