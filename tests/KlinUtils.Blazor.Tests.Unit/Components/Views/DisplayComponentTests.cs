using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Common.Enums;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class DisplayComponentTests : BunitContext
{
    [Fact]
    public void Badge_ShouldUseTypeColours_UnlessOverridden()
    {
        Render<BadgeComponent>(p => p.Add(c => c.Label, "Paid").Add(c => c.Type, AlertType.Success))
            .Find("span").ClassList.Should().Contain("bg-green-100");
        Render<BadgeComponent>(p => p.Add(c => c.Label, "Paid").Add(c => c.CssClass, "bg-black"))
            .Find("span").ClassList.Should().Contain("bg-black").And.NotContain("bg-gray-100");
    }

    [Fact]
    public void Chip_ShouldOnlyShowRemoveButton_WhenHandled()
    {
        int removed = 0;
        Render<ChipComponent>(p => p.Add(c => c.Label, "Lagos")).FindAll("button").Should().BeEmpty();

        IRenderedComponent<ChipComponent> cut = Render<ChipComponent>(p => p.Add(c => c.Label, "Lagos").Add(c => c.OnRemove, () => removed++));
        cut.Find("[aria-label='Remove Lagos']").Click();

        removed.Should().Be(1);
    }

    [Theory]
    [InlineData("Ada Lovelace", "AL")]
    [InlineData("Ada King Lovelace", "AL")]
    [InlineData("ada", "A")]
    [InlineData("", "?")]
    public void Avatar_ShouldShowInitials(string name, string expected)
    {
        Render<AvatarComponent>(p => p.Add(c => c.Name, name)).Find("span").TextContent.Should().Be(expected);
    }

    [Fact]
    public void Avatar_ShouldFallBackToInitials_WhenImageFails()
    {
        IRenderedComponent<AvatarComponent> cut = Render<AvatarComponent>(p => p
            .Add(c => c.Name, "Ada Lovelace")
            .Add(c => c.ImageUrl, new Uri("/missing.png", UriKind.Relative)));

        cut.Find("img").TriggerEvent("onerror", new Microsoft.AspNetCore.Components.Web.ErrorEventArgs());

        cut.FindAll("img").Should().BeEmpty();
        cut.Markup.Should().Contain("AL");
    }

    [Fact]
    public void Card_ShouldRenderOnlyTheSectionsProvided()
    {
        IRenderedComponent<CardComponent> cut = Render<CardComponent>(p => p.Add(c => c.Title, "Total").AddChildContent("42").AddUnmatched("id", "total"));

        cut.Find("#total h3").TextContent.Should().Be("Total");
        cut.FindAll(".border-t").Should().BeEmpty();
    }

    [Fact]
    public void Divider_ShouldSupportLabelAndVertical()
    {
        Render<DividerComponent>().FindAll("hr").Should().ContainSingle();
        Render<DividerComponent>(p => p.Add(c => c.Label, "or")).Markup.Should().Contain("or");
        Render<DividerComponent>(p => p.Add(c => c.IsVertical, true)).Find("[role=separator]").GetAttribute("aria-orientation").Should().Be("vertical");
    }

    [Theory]
    [InlineData(5, 20, "25", "width: 25%")]
    [InlineData(30, 20, "100", "width: 100%")]
    [InlineData(-1, 20, "0", "width: 0%")]
    public void ProgressBar_ShouldShowClampedPercentage(double value, double max, string expected, string style)
    {
        IRenderedComponent<ProgressBarComponent> cut = Render<ProgressBarComponent>(p => p.Add(c => c.Value, value).Add(c => c.Max, max));

        cut.Find("[role=progressbar]").GetAttribute("aria-valuenow").Should().Be(expected);
        cut.Find("[role=progressbar] > div").GetAttribute("style").Should().Be(style);
    }

    [Fact]
    public void ProgressBar_ShouldPulse_WhenValueIsUnknown()
    {
        IRenderedComponent<ProgressBarComponent> cut = Render<ProgressBarComponent>();

        cut.Find("[role=progressbar]").HasAttribute("aria-valuenow").Should().BeFalse();
        cut.Find("[role=progressbar] > div").ClassList.Should().Contain("animate-pulse");
    }

    [Fact]
    public void Placeholders_ShouldRender()
    {
        Render<SpinnerComponent>(p => p.Add(c => c.Label, "Saving")).Find("[role=status]").TextContent.Should().Contain("Saving");
        Render<SkeletonComponent>(p => p.Add(c => c.Lines, 4)).FindAll(".h-4").Should().HaveCount(4);
        Render<EmptyStateComponent>(p => p.Add(c => c.Title, "No orders").AddChildContent("<a>Add one</a>")).Markup.Should().Contain("No orders").And.Contain("Add one");
    }

    [Fact]
    public void Timeline_ShouldRenderItemsInOrder()
    {
        IRenderedComponent<TimelineComponent> cut = Render<TimelineComponent>(p => p
            .Add(c => c.Items, [new TimelineItem("Ordered", Time: "Mon"), new TimelineItem("Shipped", "By road", "Tue", AlertType.Success)]));

        cut.FindAll("li").Should().HaveCount(2);
        cut.FindAll("li")[1].TextContent.Should().Contain("Shipped").And.Contain("By road").And.Contain("Tue");
    }

    [Fact]
    public void CopyButton_ShouldWriteTextToTheClipboard()
    {
        JSInterop.SetupVoid("navigator.clipboard.writeText", "ABC-1").SetVoidResult();
        bool? isCopied = null;
        IRenderedComponent<CopyButtonComponent> cut = Render<CopyButtonComponent>(p => p.Add(c => c.Text, "ABC-1").Add(c => c.OnCopied, value => isCopied = value));

        cut.Find("button").Click();

        isCopied.Should().BeTrue();
        cut.Find("button").TextContent.Trim().Should().Be("Copied");
        cut.WaitForAssertion(() => cut.Find("button").TextContent.Trim().Should().Be("Copy"), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void CopyButton_ShouldReportRefusal()
    {
        JSInterop.SetupVoid("navigator.clipboard.writeText", _ => true).SetException(new Microsoft.JSInterop.JSException("Denied"));
        bool? isCopied = null;
        IRenderedComponent<CopyButtonComponent> cut = Render<CopyButtonComponent>(p => p.Add(c => c.OnCopied, value => isCopied = value));

        cut.Find("button").Click();

        isCopied.Should().BeFalse();
    }
}