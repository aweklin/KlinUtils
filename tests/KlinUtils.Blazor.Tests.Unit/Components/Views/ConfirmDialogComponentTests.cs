using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class ConfirmDialogComponentTests : ScriptedComponentContext
{
    [Theory]
    [InlineData("Confirm", true)]
    [InlineData("Cancel", false)]
    public async Task ShowAsync_ShouldReturnTheAnswer(string button, bool expected)
    {
        IRenderedComponent<ConfirmDialogComponent> cut = Render<ConfirmDialogComponent>(p => p.Add(c => c.Message, "Default"));

        Task<bool> answer = cut.InvokeAsync(() => cut.Instance.ShowAsync("Delete invoice 7?"));
        cut.WaitForElement("[role=alertdialog]").TextContent.Should().Contain("Delete invoice 7?").And.NotContain("Default");
        await cut.FindAll("button").Single(b => b.TextContent == button).ClickAsync();

        (await answer.WaitAsync(TimeSpan.FromSeconds(5))).Should().Be(expected);
        cut.Markup.Should().BeEmpty();
    }

    [Fact]
    public void Escape_ShouldCancel()
    {
        bool isVisible = true;
        int cancelled = 0;
        IRenderedComponent<ConfirmDialogComponent> cut = Render<ConfirmDialogComponent>(p => p
            .Bind(c => c.IsVisible, isVisible, value => isVisible = value)
            .Add(c => c.OnCancel, () => cancelled++));

        cut.Find("[role=alertdialog]").KeyDown(new KeyboardEventArgs { Key = "Escape" });

        isVisible.Should().BeFalse();
        cancelled.Should().Be(1);
    }

    [Fact]
    public void Dialog_ShouldBeLabelledAndTrapFocus()
    {
        IRenderedComponent<ConfirmDialogComponent> cut = Render<ConfirmDialogComponent>(p => p
            .Add(c => c.IsVisible, true)
            .Add(c => c.Title, "Delete?"));

        string id = cut.Find("[role=alertdialog]").GetAttribute("aria-labelledby")!;
        cut.Find($"#{id}").TextContent.Should().Be("Delete?");
        Module.VerifyInvoke("trapFocus");
    }
}