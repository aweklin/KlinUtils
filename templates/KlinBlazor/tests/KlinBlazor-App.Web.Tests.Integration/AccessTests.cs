using System.Net;

namespace KlinBlazor_App.Web.Tests.Integration;

public sealed class AccessTests(TestSite site) : IClassFixture<TestSite>
{
    private const string Admin = "admin@example.com";
    private const string AdminPassword = "Admin123!";
#if IncludeSamples
    private const string Member = "member@example.com";
#endif
    private const string MemberPassword = "Member123!";

    [Theory]
    [InlineData("/")]
#if IncludeSamples
    [InlineData("/customers")]
    [InlineData("/orders")]
    [InlineData("/team")]
    [InlineData("/settings")]
#endif
    public async Task SignedOutVisitors_AreSentToSignIn(string address)
    {
        using HttpClient browser = site.CreateBrowser();

        using HttpResponseMessage response = await browser.GetAsync(new Uri(address, UriKind.Relative));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/auth/login", response.Headers.Location!.AbsolutePath);
    }

    [Theory]
    [InlineData("/")]
#if IncludeSamples
    [InlineData("/customers")]
    [InlineData("/customers/new")]
    [InlineData("/customers/1")]
    [InlineData("/customers/1/edit")]
    [InlineData("/orders")]
    [InlineData("/orders/new")]
    [InlineData("/team")]
    [InlineData("/settings")]
    [InlineData("/help")]
#endif
    public async Task Administrators_CanOpenEveryPage(string address)
    {
        using HttpClient browser = site.CreateBrowser();
        using HttpResponseMessage signIn = await TestSite.SignInAsync(browser, Admin, AdminPassword);

        using HttpResponseMessage response = await browser.GetAsync(new Uri(address, UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("<h1", await response.Content.ReadAsStringAsync());
    }
#if IncludeSamples

    [Fact]
    public async Task Members_CannotOpenTheTeamPage()
    {
        using HttpClient browser = site.CreateBrowser();
        using HttpResponseMessage signIn = await TestSite.SignInAsync(browser, Member, MemberPassword);

        using HttpResponseMessage response = await browser.GetAsync(new Uri("/team", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/auth/access-denied", response.Headers.Location!.AbsolutePath);
    }
#endif

    [Theory]
    [InlineData("/orders", "/orders")]
    [InlineData("https://example.com", "/")]
    [InlineData("//example.com", "/")]
    public async Task SignIn_OnlyReturnsToThisSite(string returnUrl, string expected)
    {
        using HttpClient browser = site.CreateBrowser();

        using HttpResponseMessage response = await TestSite.SignInAsync(browser, Admin, AdminPassword, returnUrl);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(new Uri($"https://localhost{expected}"), new Uri(new Uri("https://localhost"), response.Headers.Location!));
    }

    [Fact]
    public async Task WrongPassword_IsRefused()
    {
        using HttpClient browser = site.CreateBrowser();

        using HttpResponseMessage response = await TestSite.SignInAsync(browser, Admin, "wrong");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("The email address or password is wrong.", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task DemoAccounts_DoNotWorkInProduction()
    {
        await using TestSite production = new() { EnvironmentName = "Production" };
        using HttpClient browser = production.CreateBrowser();

        using HttpResponseMessage response = await TestSite.SignInAsync(browser, Admin, AdminPassword);
        string page = await response.Content.ReadAsStringAsync();

        Assert.Contains("Sign-in is not set up for this environment yet.", page);
        Assert.DoesNotContain(MemberPassword, page);
    }

    [Fact]
    public async Task SignOut_NeedsTheFormToken()
    {
        using HttpClient browser = site.CreateBrowser();
        using HttpResponseMessage signIn = await TestSite.SignInAsync(browser, Admin, AdminPassword);

        using HttpResponseMessage response = await browser.PostAsync(new Uri("/auth/logout", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UnknownAddresses_AreNotFound()
    {
        using HttpClient browser = site.CreateBrowser();
        using HttpResponseMessage signIn = await TestSite.SignInAsync(browser, Admin, AdminPassword);

        using HttpResponseMessage response = await browser.GetAsync(new Uri("/nowhere", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
    }
}