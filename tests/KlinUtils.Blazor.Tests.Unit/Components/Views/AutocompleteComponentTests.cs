using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class AutocompleteComponentTests : ScriptedComponentContext
{
    private static readonly SelectItem[] Cities = [new("1", "Lagos"), new("2", "Abuja"), new("3", "Lafia")];

    private int _value;

    [Fact]
    public void Typing_ShouldFilterAndEnterShouldSelect()
    {
        IRenderedComponent<AutocompleteComponent<int>> cut = RenderCities();

        cut.Find("input").Input("la");
        cut.FindAll("[role=option]").Select(o => o.TextContent).Should().Equal("Lagos", "Lafia");

        cut.Find("input").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.Find("input").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        cut.Find("input").GetAttribute("aria-activedescendant").Should().Be(cut.FindAll("[role=option]")[1].Id);
        cut.Find("input").KeyDown(new KeyboardEventArgs { Key = "Enter" });

        _value.Should().Be(3);
        cut.Find("input").GetAttribute("value").Should().Be("Lafia");
        cut.FindAll("[role=listbox]").Should().BeEmpty();
    }

    [Fact]
    public void Blur_ShouldRestoreText_WhenNothingWasChosen()
    {
        _value = 2;
        IRenderedComponent<AutocompleteComponent<int>> cut = RenderCities();

        cut.Find("input").Input("xyz");
        cut.Find("[role=listbox]").TextContent.Should().Contain("No matches");
        cut.Find("input").Blur();

        cut.Find("input").GetAttribute("value").Should().Be("Abuja");
        _value.Should().Be(2);
    }

    [Fact]
    public void Blur_ShouldClearValue_WhenTextWasDeleted()
    {
        _value = 2;
        IRenderedComponent<AutocompleteComponent<int>> cut = RenderCities();

        cut.Find("input").Input(string.Empty);
        cut.Find("input").Blur();

        _value.Should().Be(0);
        cut.Find("input").GetAttribute("value").Should().BeEmpty();
    }

    [Fact]
    public void SearchProvider_ShouldOnlyRunForTheLastText()
    {
        List<string> searches = [];
        IRenderedComponent<AutocompleteComponent<int>> cut = Render<AutocompleteComponent<int>>(p => p
            .Add(c => c.DebounceMilliseconds, 150)
            .Add(c => c.SearchProvider, (text, _) =>
            {
                searches.Add(text);
                return Task.FromResult<IEnumerable<SelectItem>>([new SelectItem("9", $"Result for {text}")]);
            }));

        cut.Find("input").Input("a");
        cut.Find("input").Input("ab");
        cut.Markup.Should().Contain("Searching...");

        cut.WaitForAssertion(() => cut.Find("[role=option]").TextContent.Should().Be("Result for ab"), TimeSpan.FromSeconds(5));
        searches.Should().Equal("ab");

        cut.Find("[role=option]").Click();
        cut.Find("input").GetAttribute("value").Should().Be("Result for ab");
    }

    private IRenderedComponent<AutocompleteComponent<int>> RenderCities()
    {
        return Render<AutocompleteComponent<int>>(p => p.Add(c => c.Items, Cities).Bind(c => c.Value, _value, v => _value = v));
    }
}