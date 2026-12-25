using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Services.Toasts;

/// <summary>
/// Shows toast notifications from anywhere in the app. A toast container component must be on the page to display them.
/// </summary>
public interface IToastService
{
    /// <summary>
    /// Raised when a toast is added or removed.
    /// </summary>
    event EventHandler? Changed;

    /// <summary>
    /// Gets the current toasts, oldest first.
    /// </summary>
    IReadOnlyList<ToastMessage> Toasts { get; }

    /// <summary>
    /// Shows a toast.
    /// </summary>
    /// <param name="type">Specifies the kind of toast.</param>
    /// <param name="message">Specifies the text to show.</param>
    /// <param name="title">Specifies an optional heading.</param>
    /// <param name="duration">Specifies how long the toast stays. Defaults to five seconds; use <see cref="TimeSpan.Zero"/> to keep it until it is dismissed.</param>
    /// <returns>The toast's id, which can be passed to <see cref="Dismiss"/>.</returns>
    Guid Show(AlertType type, string message, string? title = null, TimeSpan? duration = null);

    /// <summary>
    /// Shows an information toast.
    /// </summary>
    /// <param name="message">Specifies the text to show.</param>
    /// <param name="title">Specifies an optional heading.</param>
    /// <returns>The toast's id.</returns>
    Guid ShowInfo(string message, string? title = null);

    /// <summary>
    /// Shows a success toast.
    /// </summary>
    /// <param name="message">Specifies the text to show.</param>
    /// <param name="title">Specifies an optional heading.</param>
    /// <returns>The toast's id.</returns>
    Guid ShowSuccess(string message, string? title = null);

    /// <summary>
    /// Shows a warning toast.
    /// </summary>
    /// <param name="message">Specifies the text to show.</param>
    /// <param name="title">Specifies an optional heading.</param>
    /// <returns>The toast's id.</returns>
    Guid ShowWarning(string message, string? title = null);

    /// <summary>
    /// Shows an error toast.
    /// </summary>
    /// <param name="message">Specifies the text to show.</param>
    /// <param name="title">Specifies an optional heading.</param>
    /// <returns>The toast's id.</returns>
    Guid ShowError(string message, string? title = null);

    /// <summary>
    /// Removes one toast. Does nothing if it has already gone.
    /// </summary>
    /// <param name="id">Specifies the id returned when the toast was shown.</param>
    void Dismiss(Guid id);

    /// <summary>
    /// Removes every toast.
    /// </summary>
    void Clear();
}