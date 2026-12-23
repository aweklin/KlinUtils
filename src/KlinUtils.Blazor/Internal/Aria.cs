namespace KlinUtils.Blazor.Internal;

/// <summary>
/// Helpers for ARIA attributes, which need the literal text "true" or "false" rather than a Blazor boolean attribute.
/// </summary>
internal static class Aria
{
    public static string Bool(bool value) => value ? "true" : "false";

    public static string NewId(string prefix) => $"{prefix}-{Guid.NewGuid():N}";
}