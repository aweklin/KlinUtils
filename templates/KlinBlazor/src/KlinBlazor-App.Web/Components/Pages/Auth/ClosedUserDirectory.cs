using System.Security.Claims;

using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Auth;

/// <summary>
/// Refuses everyone. It stands in outside Development until you register a real <see cref="IUserDirectory"/>.
/// </summary>
internal sealed partial class ClosedUserDirectory(ILogger<ClosedUserDirectory> logger) : IUserDirectory
{
    public Task<Result<ClaimsIdentity, Failure>> SignInAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        LogNotConfigured(logger);
        return Task.FromResult<Result<ClaimsIdentity, Failure>>(new UnauthorizedError("Sign-in is not set up for this environment yet."));
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Nobody can sign in: register your own IUserDirectory in DependencyManager.")]
    private static partial void LogNotConfigured(ILogger logger);
}