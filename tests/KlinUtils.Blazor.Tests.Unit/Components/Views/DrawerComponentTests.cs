using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class DrawerComponentTests : ScriptedComponentContext
{
    [Fact]
    public async Task OpenAndClose_ShouldToggleThePanel()
    {
        IRenderedComponent<DrawerComponent> cut = Render<DrawerComponent>(p => p.Add(c => c.Title, "Filters").AddChildContent("Body"));
        cut.Markup.Should().BeEmpty();

        await cut.Instance.OpenAsync();
        cut.Find("[role=dialog]").TextContent.Should().Contain("Filters").And.Contain("Body");

        await cut.Instance.CloseAsync();
        cut.Markup.Should().BeEmpty();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void BackdropClick_ShouldFollowSetting(bool closeOnClick, bool expected)
    {
        bool isOpen = true;
        IRenderedComponent<DrawerComponent> cut = Render<DrawerComponent>(p => p
            .Bind(c => c.IsOpen, isOpen, value => isOpen = value)
            .Add(c => c.CloseOnBackdropClick, closeOnClick));

        cut.Find("[aria-hidden=true]").Click();

        isOpen.Should().Be(expected);
    }

    [Fact]
    public void Escape_ShouldClose()
    {
        bool isOpen = true;
        IRenderedComponent<DrawerComponent> cut = Render<DrawerComponent>(p => p.Bind(c => c.IsOpen, isOpen, value => isOpen = value));

        cut.Find("[role=dialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        isOpen.Should().BeFalse();
    }

    [Theory]
    [InlineData(DrawerSide.Right, "right-0")]
    [InlineData(DrawerSide.Left, "left-0")]
    [InlineData(DrawerSide.Top, "top-0")]
    [InlineData(DrawerSide.Bottom, "bottom-0")]
    public void Side_ShouldPlaceThePanel(DrawerSide side, string expected)
    {
        IRenderedComponent<DrawerComponent> cut = Render<DrawerComponent>(p => p.Add(c => c.IsOpen, true).Add(c => c.Side, side));

        cut.Find("[role=dialog]").ClassList.Should().Contain(expected);
    }
}