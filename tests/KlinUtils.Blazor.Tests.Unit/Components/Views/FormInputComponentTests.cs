using System.ComponentModel.DataAnnotations;

using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components.Forms;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class FormInputComponentTests : ScriptedComponentContext
{
    private static readonly SelectItem[] Numbers = [new("1", "One"), new("2", "Two"), new("3", "Three")];

    [Fact]
    public void Switch_ShouldToggle()
    {
        bool value = false;
        IRenderedComponent<SwitchComponent> cut = Render<SwitchComponent>(p => p.Bind(c => c.Value, value, v => value = v).Add(c => c.Label, "Email me"));

        cut.Find("[role=switch]").Click();

        value.Should().BeTrue();
        cut.Find("[role=switch]").GetAttribute("aria-checked").Should().Be("true");
    }

    [Fact]
    public void RadioGroup_ShouldConvertTheChosenValue()
    {
        int value = 1;
        IRenderedComponent<RadioGroupComponent<int>> cut = Render<RadioGroupComponent<int>>(p => p
            .Add(c => c.Items, Numbers)
            .Bind(c => c.Value, value, v => value = v));
        cut.FindAll("input")[0].HasAttribute("checked").Should().BeTrue();

        cut.FindAll("input")[2].Change("3");

        value.Should().Be(3);
    }

    [Fact]
    public void Slider_ShouldParseBrowserNumber()
    {
        double value = 0;
        IRenderedComponent<SliderComponent> cut = Render<SliderComponent>(p => p.Bind(c => c.Value, value, v => value = v).Add(c => c.Step, 0.5));

        cut.Find("input").Input("12.5");

        value.Should().Be(12.5);
    }

    [Fact]
    public void Rating_ShouldSetValue_AndBeReadableWhenReadOnly()
    {
        int value = 0;
        IRenderedComponent<RatingComponent> cut = Render<RatingComponent>(p => p.Bind(c => c.Value, value, v => value = v));
        cut.Find("[aria-label='4 out of 5']").Change("4");
        value.Should().Be(4);

        Render<RatingComponent>(p => p.Add(c => c.Value, 3).Add(c => c.IsReadOnly, true))
            .Find("[role=img]").GetAttribute("aria-label").Should().Be("3 out of 5");
    }

    [Fact]
    public void PasswordField_ShouldReveal()
    {
        string value = string.Empty;
        IRenderedComponent<PasswordFieldComponent> cut = Render<PasswordFieldComponent>(p => p.Bind(c => c.Value, value, v => value = v));
        cut.Find("input").GetAttribute("type").Should().Be("password");

        cut.Find("button").Click();
        cut.Find("input").Input("secret");

        cut.Find("input").GetAttribute("type").Should().Be("text");
        value.Should().Be("secret");
    }

    [Fact]
    public void SearchField_ShouldOnlyNotifyAfterTypingStops()
    {
        List<string> values = [];
        IRenderedComponent<SearchFieldComponent> cut = Render<SearchFieldComponent>(p => p
            .Add(c => c.ValueChanged, values.Add)
            .Add(c => c.DebounceMilliseconds, 200));

        cut.Find("input").Input("a");
        cut.Find("input").Input("ab");
        values.Should().BeEmpty();

        cut.WaitForAssertion(() => values.Should().Equal("ab"), TimeSpan.FromSeconds(5));
        cut.Find("button").Click();
        values.Should().Equal("ab", string.Empty);
    }

    [Fact]
    public void TimeOnly_ShouldSetAndClear()
    {
        TimeOnly? value = new TimeOnly(9, 0);
        IRenderedComponent<TimeOnlyComponent> cut = Render<TimeOnlyComponent>(p => p.Bind(c => c.Value, value, v => value = v));
        cut.Find("input").GetAttribute("value").Should().Be("09:00");

        cut.Find("input").Change("14:30");
        value.Should().Be(new TimeOnly(14, 30));

        cut.Find("input").Change(string.Empty);
        value.Should().BeNull();
    }

    [Fact]
    public void DateRange_ShouldNeverEndBeforeItStarts()
    {
        DateOnly? start = new DateOnly(2026, 1, 1);
        DateOnly? end = new DateOnly(2026, 1, 5);
        IRenderedComponent<DateRangeComponent> cut = Render<DateRangeComponent>(p => p
            .Bind(c => c.StartDate, start, v => start = v)
            .Bind(c => c.EndDate, end, v => end = v));

        cut.FindAll("input")[0].Change("2026-02-01");

        start.Should().Be(new DateOnly(2026, 2, 1));
        end.Should().Be(start);
    }

    [Fact]
    public void MultiSelect_ShouldAddAndRemoveValues()
    {
        IReadOnlyList<int> value = [1];
        IRenderedComponent<MultiSelectComponent<int>> cut = Render<MultiSelectComponent<int>>(p => p
            .Add(c => c.Items, Numbers)
            .Bind(c => c.Value, value, v => value = v));
        cut.Find("button").TextContent.Should().Contain("One");
        cut.Find("button").Click();

        cut.FindAll("input[type=checkbox]")[1].Change(true);
        value.Should().Equal(1, 2);

        cut.FindAll("input[type=checkbox]")[0].Change(false);
        value.Should().Equal(2);
    }

    [Fact]
    public void FormField_ShouldLinkLabelAndShowError()
    {
        IRenderedComponent<FormFieldComponent> cut = Render<FormFieldComponent>(p => p
            .Add(c => c.Label, "Email").Add(c => c.For, "email").Add(c => c.Error, "Required"));

        cut.Find("label").GetAttribute("for").Should().Be("email");
        cut.Find("[role=alert]").TextContent.Should().Be("Required");
    }

    [Fact]
    public async Task Inputs_ShouldShowValidationErrorsFromEditForm()
    {
        Model model = new();
        EditContext context = new(model);
        context.EnableDataAnnotationsValidation(Services);
        IRenderedComponent<PasswordFieldComponent> cut = Render<PasswordFieldComponent>(p => p
            .AddCascadingValue(context)
            .Bind(c => c.Value, model.Password, v => model.Password = v, () => model.Password));

        await cut.InvokeAsync(() => context.ValidateAsync());
        cut.WaitForAssertion(() => cut.Find("input").GetAttribute("aria-invalid").Should().Be("true"));

        await cut.Find("input").InputAsync("long enough");
        cut.WaitForAssertion(() => cut.Find("input").HasAttribute("aria-invalid").Should().BeFalse());
        context.IsModified(() => model.Password).Should().BeTrue();
    }

    private sealed class Model
    {
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}