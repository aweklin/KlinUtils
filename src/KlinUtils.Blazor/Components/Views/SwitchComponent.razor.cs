using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Turns a setting on or off. Without a label, pass an aria-label.
/// </summary>
public sealed partial class SwitchComponent : InputComponentBase<bool>
{
    [Parameter]
    public string Label { get; set; } = string.Empty;

    [Parameter]
    public string CssClass { get; set; } = string.Empty;
}