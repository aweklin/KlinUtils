using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Internal;

/// <summary>
/// Default colours for components that are tinted by an <see cref="AlertType"/>.
/// </summary>
internal static class AlertStyles
{
    public static string Soft(AlertType type)
    {
        return type switch
        {
            AlertType.Info => "text-blue-800 bg-blue-100",
            AlertType.Warning => "text-orange-800 bg-orange-100",
            AlertType.Error => "text-red-800 bg-red-100",
            AlertType.Success => "text-green-800 bg-green-100",
            _ => "text-gray-800 bg-gray-100",
        };
    }

    public static string Solid(AlertType type)
    {
        return type switch
        {
            AlertType.Info => "bg-blue-600",
            AlertType.Warning => "bg-orange-500",
            AlertType.Error => "bg-red-600",
            AlertType.Success => "bg-green-600",
            _ => "bg-gray-500",
        };
    }

    public static string Border(AlertType type)
    {
        return type switch
        {
            AlertType.Info => "border-blue-600",
            AlertType.Warning => "border-orange-500",
            AlertType.Error => "border-red-600",
            AlertType.Success => "border-green-600",
            _ => "border-gray-400",
        };
    }
}