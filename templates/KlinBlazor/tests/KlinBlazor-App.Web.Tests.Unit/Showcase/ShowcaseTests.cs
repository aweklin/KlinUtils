using Bunit;

using KlinBlazor_App.Web.Components.Showcase;
using KlinBlazor_App.Web.Data;
using KlinBlazor_App.Web.Data.Sample;

using KlinUtils.Blazor.Extensions;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace KlinBlazor_App.Web.Tests.Unit.Showcase;

public sealed class ShowcaseTests : BunitContext
{
    public ShowcaseTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.SetupModule("./_content/KlinUtils.Blazor/klinutils.js").Mode = JSRuntimeMode.Loose;
        Services.AddToastService();
        Services.AddNavigationProvider();
        Services.AddStorageProvider();
        Services.AddSingleton(TimeProvider.System);
        Services.AddSingleton<ICustomerService, InMemoryCustomerService>();
    }

    public static TheoryData<string> Slugs => [.. ShowcaseCatalog.Entries.Select(entry => entry.Slug)];

    [Theory]
    [MemberData(nameof(Slugs))]
    public void EveryPage_ShowsItsDemosAndTheirSource(string slug)
    {
        ShowcaseEntry entry = ShowcaseCatalog.Find(slug)!;

        IRenderedComponent<ShowcaseDetailPage> page = Render<ShowcaseDetailPage>(parameters => parameters.Add(x => x.Slug, slug));

        Assert.Equal(entry.Name, page.Find("h1").TextContent);
        Assert.Equal(entry.Demos.Select(demo => demo.Source), page.FindAll("pre").Select(pre => pre.TextContent));
    }

    [Fact]
    public void EveryDemo_IsInTheCatalog()
    {
        IEnumerable<string> demos = typeof(ShowcaseCatalog).Assembly.GetTypes()
            .Where(type => type.Namespace == $"{typeof(ShowcaseCatalog).Namespace}.Demos" && typeof(IComponent).IsAssignableFrom(type))
            .Select(type => type.Name);

        Assert.Equal(demos.Order(), ShowcaseCatalog.Entries.SelectMany(entry => entry.Demos).Select(demo => demo.Component.Name).Order());
    }

    [Fact]
    public void Slugs_AreUnique()
    {
        Assert.Distinct(ShowcaseCatalog.Entries.Select(entry => entry.Slug));
    }

    [Fact]
    public void UnknownSlug_SaysSo()
    {
        IRenderedComponent<ShowcaseDetailPage> page = Render<ShowcaseDetailPage>(parameters => parameters.Add(x => x.Slug, "nothing"));

        Assert.Contains("There is no component with this name", page.Markup);
    }
}