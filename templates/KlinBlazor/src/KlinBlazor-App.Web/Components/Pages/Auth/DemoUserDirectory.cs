using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

using KlinUtils.Common.Monads.Results;

using Microsoft.AspNetCore.Authentication.Cookies;

namespace KlinBlazor_App.Web.Components.Pages.Auth;

/// <summary>
/// Accepts the demo accounts. It is only registered in the Development environment.
/// </summary>
internal sealed class DemoUserDirectory(IConfiguration configuration) : IUserDirectory
{
    public IReadOnlyList<DemoUser> Users { get; } = configuration.GetSection("DemoUsers").Get<DemoUser[]>() ?? [];

    public Task<Result<ClaimsIdentity, Failure>> SignInAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        DemoUser? user = Users.FirstOrDefault(candidate =>
            string.Equals(candidate.Email, email.Trim(), StringComparison.OrdinalIgnoreCase)
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(candidate.Password), Encoding.UTF8.GetBytes(password)));

        if (user is null)
        {
            return Task.FromResult<Result<ClaimsIdentity, Failure>>(new UnauthorizedError("The email address or password is wrong."));
        }

        Claim[] claims = [new(ClaimTypes.Name, user.Name), new(ClaimTypes.Email, user.Email), new(ClaimTypes.Role, user.Role)];
        return Task.FromResult<Result<ClaimsIdentity, Failure>>(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
    }
}