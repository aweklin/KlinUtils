using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class PopoverAndTooltipComponentTests : ScriptedComponentContext
{
    [Fact]
    public void Popover_ShouldOpenAndCloseWithEscape()
    {
        IRenderedComponent<PopoverComponent> cut = Render<PopoverComponent>(p => p.Add(c => c.Label, "Info").AddChildContent("Details"));

        cut.Find("button").Click();
        cut.Find("[role=dialog]").TextContent.Should().Contain("Details");
        cut.Instance.IsOpen.Should().BeTrue();

        cut.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        cut.FindAll("[role=dialog]").Should().BeEmpty();
    }

    [Fact]
    public void Tooltip_ShouldDescribeItsContent()
    {
        IRenderedComponent<TooltipComponent> cut = Render<TooltipComponent>(p => p.Add(c => c.Text, "Saves the form").AddChildContent("<button>Save</button>"));

        string id = cut.Find("[aria-describedby]").GetAttribute("aria-describedby")!;
        cut.Find($"#{id}").TextContent.Should().Be("Saves the form");
    }
}