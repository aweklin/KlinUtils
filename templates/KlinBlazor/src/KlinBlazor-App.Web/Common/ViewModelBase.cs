using KlinUtils.Common.Enums;
using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Common;

/// <summary>
/// Holds the message a page shows after an action, ready to pass to an <c>AlertComponent</c>.
/// </summary>
public abstract class ViewModelBase
{
    public AlertType AlertType { get; private set; } = AlertType.None;

    public string Message { get; private set; } = string.Empty;

    public IReadOnlyList<string> ErrorData { get; private set; } = [];

    public bool HasError => AlertType is AlertType.Error or AlertType.Warning;

    internal void UpdateResponse(AlertType alertType, string message)
    {
        AlertType = alertType;
        Message = message;
        ErrorData = [];
    }

    internal void UpdateResponse(Failure failure)
    {
        string[] messages = [.. failure.Errors.Select(error => error.Message)];
        bool isList = messages.Length > 1;

        AlertType = AlertType.Error;
        Message = isList ? "Please fix these problems:" : failure.FirstErrorAsString;
        ErrorData = isList ? messages : [];
    }

    internal void ResetResponse()
    {
        UpdateResponse(AlertType.None, string.Empty);
    }
}