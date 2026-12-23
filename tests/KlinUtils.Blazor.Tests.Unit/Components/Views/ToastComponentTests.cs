using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Extensions;
using KlinUtils.Blazor.Services.Toasts;
using KlinUtils.Common.Enums;

using Microsoft.Extensions.DependencyInjection;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class ToastComponentTests : BunitContext
{
    private readonly IToastService _toasts;

    public ToastComponentTests()
    {
        Services.AddToastService();
        _toasts = Services.GetRequiredService<IToastService>();
    }

    [Theory]
    [InlineData(AlertType.Success, "status")]
    [InlineData(AlertType.Error, "alert")]
    public void Show_ShouldRenderToastWithMatchingRole(AlertType type, string role)
    {
        IRenderedComponent<ToastContainerComponent> cut = Render<ToastContainerComponent>();

        _toasts.Show(type, "Saved", "Customer");

        cut.WaitForAssertion(() => cut.Find($"[role={role}]").TextContent.Should().Contain("Saved").And.Contain("Customer"));
    }

    [Fact]
    public void Toast_ShouldDisappear_WhenDurationEnds()
    {
        IRenderedComponent<ToastContainerComponent> cut = Render<ToastContainerComponent>();

        _toasts.Show(AlertType.Info, "Brief", duration: TimeSpan.FromMilliseconds(50));

        cut.WaitForAssertion(() => _toasts.Toasts.Should().BeEmpty());
        cut.WaitForAssertion(() => cut.FindAll("[role=status]").Should().BeEmpty());
    }

    [Fact]
    public async Task Toast_ShouldStay_WhileHovered()
    {
        IRenderedComponent<ToastContainerComponent> cut = Render<ToastContainerComponent>();
        _toasts.Show(AlertType.Info, "Read me", duration: TimeSpan.FromMilliseconds(400));
        await cut.WaitForElement("[role=status]").MouseEnterAsync();

        await Task.Delay(700);
        _toasts.Toasts.Should().ContainSingle();

        await cut.Find("[role=status]").MouseLeaveAsync();
        cut.WaitForAssertion(() => _toasts.Toasts.Should().BeEmpty(), TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void DismissButton_ShouldRemoveOnlyItsToast()
    {
        IRenderedComponent<ToastContainerComponent> cut = Render<ToastContainerComponent>();
        _toasts.Show(AlertType.Info, "First", duration: TimeSpan.Zero);
        _toasts.Show(AlertType.Info, "Second", duration: TimeSpan.Zero);
        cut.WaitForAssertion(() => cut.FindAll("button").Should().HaveCount(2));

        cut.Find("button").Click();

        _toasts.Toasts.Should().ContainSingle().Which.Message.Should().Be("Second");
    }

    [Fact]
    public void Container_ShouldLimitVisibleToasts()
    {
        IRenderedComponent<ToastContainerComponent> cut = Render<ToastContainerComponent>(p => p.Add(c => c.MaxVisible, 1));
        _toasts.Show(AlertType.Info, "First", duration: TimeSpan.Zero);
        _toasts.Show(AlertType.Info, "Second", duration: TimeSpan.Zero);

        cut.WaitForAssertion(() => cut.FindAll("[role=status]").Should().ContainSingle().Which.TextContent.Should().Contain("First"));
        cut.Find("button").Click();
        cut.WaitForAssertion(() => cut.Find("[role=status]").TextContent.Should().Contain("Second"));
    }

    [Fact]
    public void ShowHelpers_ShouldUseTheirType_AndClearShouldRemoveAll()
    {
        _toasts.ShowInfo("a");
        _toasts.ShowSuccess("b");
        _toasts.ShowWarning("c");
        _toasts.ShowError("d");

        _toasts.Toasts.Select(toast => toast.Type).Should().Equal(AlertType.Info, AlertType.Success, AlertType.Warning, AlertType.Error);

        _toasts.Clear();
        _toasts.Toasts.Should().BeEmpty();
    }

    [Fact]
    public void Show_ShouldRejectEmptyMessage()
    {
        Action act = () => _toasts.ShowInfo(" ");

        act.Should().Throw<ArgumentException>();
    }
}