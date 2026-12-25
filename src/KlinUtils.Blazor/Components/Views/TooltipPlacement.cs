namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// The side of its target that a tooltip appears on.
/// </summary>
public enum TooltipPlacement
{
    /// <summary>
    /// Above the target.
    /// </summary>
    Top = 0,

    /// <summary>
    /// Below the target.
    /// </summary>
    Bottom,

    /// <summary>
    /// To the left of the target.
    /// </summary>
    Left,

    /// <summary>
    /// To the right of the target.
    /// </summary>
    Right,
}