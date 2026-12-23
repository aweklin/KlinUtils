namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Where a menu or popover opens in relation to its trigger.
/// </summary>
public enum OverlayPlacement
{
    /// <summary>
    /// Below the trigger, aligned with its left edge.
    /// </summary>
    BottomStart = 0,

    /// <summary>
    /// Below the trigger, aligned with its right edge.
    /// </summary>
    BottomEnd,

    /// <summary>
    /// Above the trigger, aligned with its left edge.
    /// </summary>
    TopStart,

    /// <summary>
    /// Above the trigger, aligned with its right edge.
    /// </summary>
    TopEnd,
}