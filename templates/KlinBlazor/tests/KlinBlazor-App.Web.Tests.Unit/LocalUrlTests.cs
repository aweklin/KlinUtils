using KlinBlazor_App.Web.Common;

namespace KlinBlazor_App.Web.Tests.Unit;

public sealed class LocalUrlTests
{
    [Theory]
    [InlineData("/orders")]
    [InlineData("/orders?page=2")]
    [InlineData("/")]
    public void OrHome_KeepsAddressesInThisApp(string url)
    {
        Assert.Equal(url, LocalUrl.OrHome(url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("orders")]
    [InlineData("https://example.com")]
    [InlineData("//example.com")]
    [InlineData("/\\example.com")]
    [InlineData("/\t/example.com")]
    [InlineData("javascript:alert(1)")]
    public void OrHome_SendsEverythingElseHome(string? url)
    {
        Assert.Equal("/", LocalUrl.OrHome(url));
    }
}