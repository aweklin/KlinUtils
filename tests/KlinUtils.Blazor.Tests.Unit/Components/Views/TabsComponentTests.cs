using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class TabsComponentTests : ScriptedComponentContext
{
    [Fact]
    public void FirstTab_ShouldBeActiveByDefault()
    {
        IRenderedComponent<TabsComponent> cut = RenderTabs();

        cut.Find("[aria-selected=true]").TextContent.Trim().Should().Be("One");
        cut.Find("[role=tabpanel]").TextContent.Should().Contain("First body");
    }

    [Fact]
    public void Click_ShouldActivateTabAndNotify()
    {
        string? active = null;
        IRenderedComponent<TabsComponent> cut = RenderTabs(value => active = value);

        cut.FindAll("[role=tab]")[2].Click();

        active.Should().Be("three");
        cut.Find("[role=tabpanel]").TextContent.Should().Contain("Third body");
        cut.FindAll("[aria-selected=true]").Should().ContainSingle();
    }

    [Theory]
    [InlineData("ArrowRight", "Three")]
    [InlineData("ArrowLeft", "Three")]
    [InlineData("End", "Three")]
    [InlineData("Home", "One")]
    public void Keys_ShouldMoveBetweenEnabledTabs(string key, string expected)
    {
        IRenderedComponent<TabsComponent> cut = RenderTabs();

        cut.Find("[role=tablist]").KeyDown(new KeyboardEventArgs { Key = key });

        cut.Find("[aria-selected=true]").TextContent.Trim().Should().Be(expected);
    }

    [Fact]
    public void Tab_ShouldThrow_WhenOutsideTabs()
    {
        Action act = () => Render<TabComponent>(p => p.Add(c => c.Title, "Lost"));

        act.Should().Throw<InvalidOperationException>().WithMessage("*TabsComponent*");
    }

    private IRenderedComponent<TabsComponent> RenderTabs(Action<string?>? onChange = null)
    {
        return Render<TabsComponent>(p => p
            .Add(c => c.ActiveKeyChanged, value => onChange?.Invoke(value))
            .AddChildContent<TabComponent>(t => t.Add(c => c.Title, "One").AddChildContent("First body"))
            .AddChildContent<TabComponent>(t => t.Add(c => c.Title, "Two").Add(c => c.IsDisabled, true).AddChildContent("Second body"))
            .AddChildContent<TabComponent>(t => t.Add(c => c.Title, "Three").Add(c => c.Key, "three").AddChildContent("Third body")));
    }
}