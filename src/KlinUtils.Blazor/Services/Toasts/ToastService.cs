using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Services.Toasts;

internal sealed class ToastService : IToastService
{
    private static readonly TimeSpan DefaultDuration = TimeSpan.FromSeconds(5);

    private readonly Lock _lock = new();
    private readonly List<ToastMessage> _toasts = [];

    public event EventHandler? Changed;

    public IReadOnlyList<ToastMessage> Toasts
    {
        get
        {
            lock (_lock)
            {
                return [.. _toasts];
            }
        }
    }

    public Guid Show(AlertType type, string message, string? title = null, TimeSpan? duration = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        ToastMessage toast = new(Guid.NewGuid(), type, message, title, duration ?? DefaultDuration);
        lock (_lock)
        {
            _toasts.Add(toast);
        }

        Changed?.Invoke(this, EventArgs.Empty);
        return toast.Id;
    }

    public Guid ShowInfo(string message, string? title = null) => Show(AlertType.Info, message, title);

    public Guid ShowSuccess(string message, string? title = null) => Show(AlertType.Success, message, title);

    public Guid ShowWarning(string message, string? title = null) => Show(AlertType.Warning, message, title);

    public Guid ShowError(string message, string? title = null) => Show(AlertType.Error, message, title);

    public void Dismiss(Guid id)
    {
        bool isRemoved;
        lock (_lock)
        {
            isRemoved = _toasts.RemoveAll(toast => toast.Id == id) > 0;
        }

        if (isRemoved)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _toasts.Clear();
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }
}