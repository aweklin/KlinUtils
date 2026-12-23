using System.Linq.Expressions;

using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shared behaviour for form inputs: two-way binding, enabling and disabling, and validation inside an <see cref="EditForm"/>.
/// </summary>
/// <typeparam name="T">The type of the value being edited.</typeparam>
public abstract class InputComponentBase<T> : ComponentBase, IDisposable
{
    private EditContext? _subscribedContext;
    private FieldIdentifier? _field;
    private bool _isDisposed;

    [Parameter]
    public T Value { get; set; } = default!;

    [Parameter]
    public EventCallback<T> ValueChanged { get; set; }

    /// <summary>
    /// Gets or sets the expression that identifies the bound field. Blazor fills it in when you use @bind-Value.
    /// </summary>
    [Parameter]
    public Expression<Func<T>>? ValueExpression { get; set; }

    [Parameter]
    public bool IsDisabled { get; set; }

    [Parameter]
    public bool IsRequired { get; set; }

    /// <summary>
    /// Gets or sets extra attributes for the input element, such as id, name or aria-label.
    /// </summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    public bool IsEnabled => !IsDisabled;

    /// <summary>
    /// Gets a value indicating whether the surrounding form has a validation error for this field.
    /// </summary>
    public bool IsInvalid => _field is { } identifier && EditContext?.GetValidationMessages(identifier).Any() == true;

    [CascadingParameter]
    protected EditContext? EditContext { get; set; }

    /// <summary>
    /// Gets the value for aria-invalid, which is left out while the field is valid.
    /// </summary>
    protected string? AriaInvalid => IsInvalid ? Aria.Bool(true) : null;

    /// <summary>
    /// Changes the value and tells the parent and the surrounding form.
    /// </summary>
    /// <param name="value">Specifies the new value.</param>
    /// <returns>A task that completes once the parent has handled the change.</returns>
    public Task SetValue(T value)
    {
        return InvokeAsync(async () =>
        {
            Value = value;
            StateHasChanged();
            await ValueChanged.InvokeAsync(value).ConfigureAwait(true);
            if (_field is { } identifier)
            {
                EditContext?.NotifyFieldChanged(identifier);
            }
        });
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

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing && !_isDisposed)
        {
            _isDisposed = true;
            Subscribe(null);
        }
    }

    protected override void OnParametersSet()
    {
        _field = ValueExpression is null ? null : FieldIdentifier.Create(ValueExpression);
        if (_subscribedContext != EditContext)
        {
            Subscribe(EditContext);
        }
    }

    private void Subscribe(EditContext? context)
    {
        if (_subscribedContext is not null)
        {
            _subscribedContext.OnValidationStateChanged -= OnValidationStateChanged;
        }

        _subscribedContext = context;
        if (context is not null)
        {
            context.OnValidationStateChanged += OnValidationStateChanged;
        }
    }

    private void OnValidationStateChanged(object? sender, ValidationStateChangedEventArgs e)
    {
        InvokeAsync(StateHasChanged);
    }
}