using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A password input with a button that shows what was typed.
/// </summary>
public sealed partial class PasswordFieldComponent : InputComponentBase<string>
{
    private bool _isRevealed;

    [Parameter]
    public string Placeholder { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the hint for password managers. Use "new-password" on sign-up and change-password forms.
    /// </summary>
    [Parameter]
    public string AutoComplete { get; set; } = "current-password";

    [Parameter]
    public string ShowText { get; set; } = "Show";

    [Parameter]
    public string HideText { get; set; } = "Hide";

    [Parameter]
    public string RevealLabel { get; set; } = "Show password";

    [Parameter]
    public string CssClass { get; set; } = "w-full mt-1 py-2 pl-4 pr-16 border rounded focus:ring-green-500 focus:border-green-500";
}