using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Lets the user pick one option from a short list that is always visible.
/// </summary>
/// <typeparam name="T">The type of the value, such as a string, number or enum.</typeparam>
public sealed partial class RadioGroupComponent<T> : InputComponentBase<T>
{
    private readonly string _name = Aria.NewId("radio");

    [Parameter]
    public IEnumerable<SelectItem> Items { get; set; } = [];

    /// <summary>
    /// Gets or sets the question that the options answer.
    /// </summary>
    [Parameter]
    public string? Legend { get; set; }

    [Parameter]
    public bool IsInline { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "text-left";

    private Task SelectAsync(SelectItem item)
    {
        return OptionConverter.TryParse(item.Value, out T value) ? SetValue(value) : Task.CompletedTask;
    }
}