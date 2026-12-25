namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One step of a stepper.
/// </summary>
/// <param name="Title">The step's name.</param>
/// <param name="Description">Optional text under the name.</param>
public sealed record StepItem(string Title, string? Description = null);