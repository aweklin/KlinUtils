using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class AccordionComponentTests : BunitContext
{
    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public void OpeningASection_ShouldCloseOthers_UnlessMultipleAllowed(bool allowMultiple, int expectedOpen)
    {
        IRenderedComponent<AccordionComponent> cut = Render<AccordionComponent>(p => p
            .Add(c => c.AllowMultiple, allowMultiple)
            .AddChildContent<AccordionItemComponent>(i => i.Add(c => c.Title, "A").Add(c => c.IsExpanded, true).AddChildContent("Body A"))
            .AddChildContent<AccordionItemComponent>(i => i.Add(c => c.Title, "B").AddChildContent("Body B")));

        cut.FindAll("button")[1].Click();

        cut.FindAll("[role=region]").Should().HaveCount(expectedOpen);
        cut.Markup.Should().Contain("Body B");
        cut.FindAll("button")[1].GetAttribute("aria-expanded").Should().Be("true");
    }
}