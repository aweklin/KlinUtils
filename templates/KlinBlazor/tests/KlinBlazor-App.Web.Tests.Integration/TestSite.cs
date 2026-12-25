using System.Text.RegularExpressions;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace KlinBlazor_App.Web.Tests.Integration;

/// <summary>
/// Runs the whole app in memory.
/// </summary>
public sealed partial class TestSite : WebApplicationFactory<Program>
{
    public string EnvironmentName { get; init; } = "Development";

    /// <summary>
    /// Fills in the sign-in form, as a browser would.
    /// </summary>
    /// <param name="browser">The client that keeps the cookies.</param>
    /// <param name="email">The email address to type.</param>
    /// <param name="password">The password to type.</param>
    /// <param name="returnUrl">Where to go afterwards.</param>
    /// <returns>The answer to the form.</returns>
    public static async Task<HttpResponseMessage> SignInAsync(HttpClient browser, string email, string password, string returnUrl = "/")
    {
        Uri address = new($"/auth/login?returnUrl={Uri.EscapeDataString(returnUrl)}", UriKind.Relative);
        ArgumentNullException.ThrowIfNull(browser);

        string page = await browser.GetStringAsync(address);
        using FormUrlEncodedContent form = new(new Dictionary<string, string>
        {
            ["_handler"] = "login",
            ["__RequestVerificationToken"] = TokenPattern().Match(page).Groups[1].Value,
            ["Request.Email"] = email,
            ["Request.Password"] = password,
        });
        return await browser.PostAsync(address, form);
    }

    public HttpClient CreateBrowser()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"),
        });
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(EnvironmentName);
    }

    [GeneratedRegex("name=\"__RequestVerificationToken\" value=\"([^\"]+)\"")]
    private static partial Regex TokenPattern();
}