using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class NavigationComponentTests : BunitContext
{
    [Theory]
    [InlineData(1, "1 2 … 10")]
    [InlineData(5, "1 … 4 5 6 … 10")]
    [InlineData(4, "1 2 3 4 5 … 10")]
    [InlineData(10, "1 … 9 10")]
    [InlineData(99, "1 … 9 10")]
    public void Pagination_ShouldShowPagesAroundCurrent(int page, string expected)
    {
        IRenderedComponent<PaginationComponent> cut = Render<PaginationComponent>(p => p.Add(c => c.TotalItems, 95).Add(c => c.CurrentPage, page));

        string pages = string.Join(' ', cut.FindAll("nav > *").Skip(1).SkipLast(1).Select(e => e.TextContent));
        pages.Should().Be(expected);
    }

    [Fact]
    public void Pagination_ShouldNotifyAndStopAtTheEnds()
    {
        int page = 1;
        IRenderedComponent<PaginationComponent> cut = Render<PaginationComponent>(p => p
            .Add(c => c.TotalItems, 20)
            .Bind(c => c.CurrentPage, page, value => page = value));
        cut.Find("[aria-label='Previous page']").HasAttribute("disabled").Should().BeTrue();

        cut.Find("[aria-label='Next page']").Click();

        page.Should().Be(2);
        cut.Find("[aria-label='Next page']").HasAttribute("disabled").Should().BeTrue();
        cut.Find("[aria-current=page]").TextContent.Should().Be("2");
    }

    [Fact]
    public void Pagination_ShouldRenderNothing_WhenThereAreNoItems()
    {
        Render<PaginationComponent>().Markup.Trim().Should().BeEmpty();
    }

    [Fact]
    public void Breadcrumb_ShouldLinkAllButTheCurrentPage()
    {
        IRenderedComponent<BreadcrumbComponent> cut = Render<BreadcrumbComponent>(p => p
            .Add(c => c.Items, [new BreadcrumbItem("Home", "/"), new BreadcrumbItem("Orders", "/orders"), new BreadcrumbItem("Order 7", "/orders/7")]));

        cut.FindAll("a").Select(a => a.TextContent).Should().Equal("Home", "Orders");
        cut.Find("[aria-current=page]").TextContent.Should().Be("Order 7");
    }

    [Fact]
    public void Stepper_ShouldMarkCurrentAndLetUserGoBack()
    {
        int step = 1;
        IRenderedComponent<StepperComponent> cut = Render<StepperComponent>(p => p
            .Add(c => c.Steps, [new StepItem("Cart"), new StepItem("Pay"), new StepItem("Done")])
            .Add(c => c.CanSelectCompleted, true)
            .Bind(c => c.CurrentStep, step, value => step = value));

        cut.Find("[aria-current=step]").TextContent.Should().Contain("Pay");
        cut.FindAll("button").Should().ContainSingle().Which.Click();

        step.Should().Be(0);
    }
}