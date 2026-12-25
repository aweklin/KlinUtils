using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Asks the user to confirm or cancel an action.
/// </summary>
public sealed partial class ConfirmDialogComponent : ComponentBase, IDisposable
{
    private readonly string _titleId = Aria.NewId("confirm-title");
    private readonly string _messageId = Aria.NewId("confirm-message");
    private TaskCompletionSource<bool>? _answer;
    private string? _message;

    [Parameter]
    public bool IsVisible { get; set; }

    [Parameter]
    public EventCallback<bool> IsVisibleChanged { get; set; }

    [Parameter]
    public string Title { get; set; } = "Are you sure?";

    [Parameter]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets custom content shown instead of the message.
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string ConfirmLabel { get; set; } = "Confirm";

    [Parameter]
    public string CancelLabel { get; set; } = "Cancel";

    /// <summary>
    /// Gets or sets a value indicating whether the confirm button is red, for actions that lose data.
    /// </summary>
    [Parameter]
    public bool IsDestructive { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "w-full max-w-md rounded-lg bg-white p-6 text-left shadow-xl outline-none";

    [Parameter]
    public EventCallback OnConfirm { get; set; }

    [Parameter]
    public EventCallback OnCancel { get; set; }

    /// <summary>
    /// Opens the dialog and waits for the user's answer.
    /// </summary>
    /// <param name="message">Specifies a message to show this time instead of <see cref="Message"/>.</param>
    /// <returns><see langword="true"/> if the user confirmed; <see langword="false"/> if they cancelled.</returns>
    public async Task<bool> ShowAsync(string? message = null)
    {
        _answer?.TrySetResult(false);
        TaskCompletionSource<bool> answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _answer = answer;
        _message = message;
        await InvokeAsync(() => SetVisibleAsync(true)).ConfigureAwait(true);

        return await answer.Task.ConfigureAwait(true);
    }

    public void Dispose()
    {
        _answer?.TrySetResult(false);
    }

    private Task ConfirmAsync()
    {
        return CloseAsync(true, OnConfirm);
    }

    private Task CancelAsync()
    {
        return CloseAsync(false, OnCancel);
    }

    private async Task CloseAsync(bool isConfirmed, EventCallback callback)
    {
        TaskCompletionSource<bool>? answer = _answer;
        _answer = null;
        await SetVisibleAsync(false).ConfigureAwait(true);
        _message = null;
        answer?.TrySetResult(isConfirmed);
        await callback.InvokeAsync().ConfigureAwait(true);
    }

    private Task SetVisibleAsync(bool isVisible)
    {
        IsVisible = isVisible;
        StateHasChanged();
        return IsVisibleChanged.InvokeAsync(isVisible);
    }
}