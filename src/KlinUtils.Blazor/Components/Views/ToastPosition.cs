namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// The corner or edge of the screen where toasts appear.
/// </summary>
public enum ToastPosition
{
    /// <summary>
    /// The top right corner.
    /// </summary>
    TopRight = 0,

    /// <summary>
    /// The top left corner.
    /// </summary>
    TopLeft,

    /// <summary>
    /// The middle of the top edge.
    /// </summary>
    TopCenter,

    /// <summary>
    /// The bottom right corner.
    /// </summary>
    BottomRight,

    /// <summary>
    /// The bottom left corner.
    /// </summary>
    BottomLeft,

    /// <summary>
    /// The middle of the bottom edge.
    /// </summary>
    BottomCenter,
}