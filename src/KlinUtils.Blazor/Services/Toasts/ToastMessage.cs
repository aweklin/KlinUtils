using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Services.Toasts;

/// <summary>
/// A single toast notification.
/// </summary>
/// <param name="Id">Identifies the toast, for example to dismiss it.</param>
/// <param name="Type">Controls the colour, and how urgently screen readers announce the toast.</param>
/// <param name="Message">The text to show.</param>
/// <param name="Title">An optional heading above the message.</param>
/// <param name="Duration">How long the toast stays on screen. Zero or less keeps it until it is dismissed.</param>
public sealed record ToastMessage(Guid Id, AlertType Type, string Message, string? Title, TimeSpan Duration);