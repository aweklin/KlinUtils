using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One event on a timeline.
/// </summary>
/// <param name="Title">What happened.</param>
/// <param name="Description">Optional details.</param>
/// <param name="Time">When it happened, already formatted for display.</param>
/// <param name="Type">Controls the colour of the marker.</param>
public sealed record TimelineItem(string Title, string? Description = null, string? Time = null, AlertType Type = AlertType.None);