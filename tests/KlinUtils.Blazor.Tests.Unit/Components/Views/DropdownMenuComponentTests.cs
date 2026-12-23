using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class DropdownMenuComponentTests : ScriptedComponentContext
{
    [Fact]
    public void Trigger_ShouldOpenAndCloseMenu()
    {
        IRenderedComponent<DropdownMenuComponent> cut = RenderMenu();
        cut.FindAll("[role=menu]").Should().BeEmpty();
        cut.Find("button").GetAttribute("aria-expanded").Should().Be("false");

        cut.Find("button").Click();
        cut.FindAll("[role=menuitem]").Should().HaveCount(3);
        cut.Find("button").GetAttribute("aria-expanded").Should().Be("true");

        cut.Find("[aria-hidden=true].fixed").Click();
        cut.FindAll("[role=menu]").Should().BeEmpty();
    }

    [Fact]
    public void Item_ShouldRaiseClickAndCloseMenu()
    {
        int clicks = 0;
        IRenderedComponent<DropdownMenuComponent> cut = RenderMenu(() => clicks++);
        cut.Find("button").Click();

        cut.Find("[role=menuitem]").Click();

        clicks.Should().Be(1);
        cut.FindAll("[role=menu]").Should().BeEmpty();
    }

    [Fact]
    public void ArrowKeys_ShouldSkipDisabledItemsAndWrap()
    {
        IRenderedComponent<DropdownMenuComponent> cut = RenderMenu();
        cut.Find("button").Click();
        cut.WaitForAssertion(() => JSInterop.VerifyFocusAsyncInvoke(1));

        // Edit (first) -> View (Archive is disabled) -> Edit again.
        cut.Find("[role=menu]").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.Find("[role=menu]").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });

        object?[] focused = [.. JSInterop.VerifyFocusAsyncInvoke(3).Select(call => call.Arguments[0])];
        focused[0].Should().Be(focused[2]).And.NotBe(focused[1]);
    }

    [Fact]
    public void Escape_ShouldCloseMenu()
    {
        IRenderedComponent<DropdownMenuComponent> cut = RenderMenu();
        cut.Find("button").Click();

        cut.Find("[role=menu]").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        cut.FindAll("[role=menu]").Should().BeEmpty();
    }

    [Fact]
    public void ItemWithHref_ShouldRenderLink()
    {
        IRenderedComponent<DropdownMenuComponent> cut = RenderMenu();
        cut.Find("button").Click();

        cut.Find("a[role=menuitem]").GetAttribute("href").Should().Be("/view");
    }

    private IRenderedComponent<DropdownMenuComponent> RenderMenu(Action? onEdit = null)
    {
        return Render<DropdownMenuComponent>(p => p
            .AddChildContent<DropdownMenuItemComponent>(i => i.Add(c => c.Label, "Edit").Add(c => c.OnClick, () => onEdit?.Invoke()))
            .AddChildContent<DropdownMenuItemComponent>(i => i.Add(c => c.Label, "Archive").Add(c => c.IsDisabled, true))
            .AddChildContent<DropdownMenuItemComponent>(i => i.Add(c => c.Label, "View").Add(c => c.Href, "/view")));
    }
}