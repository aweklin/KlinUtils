using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

public partial class NumberTextFieldComponent<T> : ComponentBase
{
    private string? _inputText;
    private T _inputValue = default!;

    [Parameter]
    public T Value { get; set; } = default!;

    [Parameter]
    public string CssClass { get; set; } = "w-full mt-1 px-4 py-2 border rounded focus:ring-green-500 focus:border-green-500";

    [Parameter]
    public string Placeholder { get; set; } = string.Empty;

    [Parameter]
    public EventCallback<T> ValueChanged { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public bool IsRequired { get; set; }

    public bool IsEnabled => !IsDisabled;

    protected string CurrentValueAsString
    {
        // While the user is typing, show exactly what they typed so the field is not reformatted under the cursor.
        get => _inputText is not null && EqualityComparer<T>.Default.Equals(Value, _inputValue)
            ? _inputText
            : BindConverter.FormatValue(Value, CultureInfo.CurrentCulture)?.ToString() ?? string.Empty;
        set
        {
            if (TryParse(value, out T parsedValue))
            {
                Value = parsedValue;
                ValueChanged.InvokeAsync(Value);
            }
        }
    }

    public async Task SetValue(T value)
    {
        Value = value;
        await InvokeAsync(() => ValueChanged.InvokeAsync(Value)).ConfigureAwait(false);
    }

    public Task OnValueChanged([NotNull] ChangeEventArgs changeEventArgs)
    {
        string input = changeEventArgs.Value?.ToString() ?? string.Empty;
        bool isValid = TryParse(input, out T parsedValue);
        if (isValid)
        {
            Value = parsedValue;
        }

        _inputText = input;
        _inputValue = Value;

        return isValid ? ValueChanged.InvokeAsync(Value) : Task.CompletedTask;
    }

    public void Disable()
    {
        IsDisabled = true;
        InvokeAsync(StateHasChanged);
    }

    public void Enable()
    {
        IsDisabled = false;
        InvokeAsync(StateHasChanged);
    }

    private static bool TryParse(string? input, out T value)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            value = default!;
            return true;
        }

        if (HasValidGrouping(input) &&
            BindConverter.TryConvertTo(input, CultureInfo.CurrentCulture, out T? parsedValue))
        {
            value = parsedValue!;
            return true;
        }

        value = default!;
        return false;
    }

    /// <summary>
    /// .NET ignores where group separators appear, so "1,5" would parse as 15. Only accept a separator that
    /// is followed by a complete group, as in "1,500".
    /// </summary>
    private static bool HasValidGrouping(string input)
    {
        NumberFormatInfo format = CultureInfo.CurrentCulture.NumberFormat;
        string integerPart = input.Trim().Split(format.NumberDecimalSeparator)[0];
        int lastSeparator = integerPart.LastIndexOf(format.NumberGroupSeparator, StringComparison.Ordinal);

        return lastSeparator < 0 ||
            integerPart.Length - lastSeparator - format.NumberGroupSeparator.Length == format.NumberGroupSizes[0];
    }

    private void OnInputCommitted()
    {
        _inputText = null;
    }
}