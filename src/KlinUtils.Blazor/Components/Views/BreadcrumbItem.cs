namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// One step of a breadcrumb trail.
/// </summary>
/// <param name="Text">The text to show.</param>
/// <param name="Href">The page to link to. Leave it empty for text without a link.</param>
public sealed record BreadcrumbItem(string Text, string? Href = null);