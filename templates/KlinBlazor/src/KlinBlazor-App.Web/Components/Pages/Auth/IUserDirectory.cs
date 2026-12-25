using System.Security.Claims;

using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Auth;

/// <summary>
/// Checks who is signing in. Implement it with your own identity provider.
/// </summary>
public interface IUserDirectory
{
    /// <summary>
    /// Checks an email address and password.
    /// </summary>
    /// <param name="email">The email address as typed.</param>
    /// <param name="password">The password as typed.</param>
    /// <param name="cancellationToken">Cancels the check.</param>
    /// <returns>The user's claims, including their name and role, or why they cannot sign in.</returns>
    Task<Result<ClaimsIdentity, Failure>> SignInAsync(string email, string password, CancellationToken cancellationToken = default);
}