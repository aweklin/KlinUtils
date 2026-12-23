using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Adds a label, help text and an error message to an input.
/// </summary>
public sealed partial class FormFieldComponent : ComponentBase
{
    [Parameter]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the id of the input that the label belongs to. Leave it empty to label a single input placed inside.
    /// </summary>
    [Parameter]
    public string? For { get; set; }

    [Parameter]
    public string? HelpText { get; set; }

    [Parameter]
    public string? Error { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to mark the label with an asterisk. Set the input's own IsRequired as well.
    /// </summary>
    [Parameter]
    public bool IsRequired { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "mb-4 text-left";
}