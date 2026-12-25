using Bunit;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

public class DataTableComponentTests : BunitContext
{
    private static readonly Person[] People = [new("Chidi", 30), new("Ada", 41), new("Bola", 25)];

    [Fact]
    public void ShouldRenderColumnsAndRows()
    {
        IRenderedComponent<DataTableComponent<Person>> cut = RenderTable();

        cut.FindAll("th").Select(th => th.TextContent.Trim()).First().Should().StartWith("Name");
        Names(cut).Should().Equal("Chidi", "Ada", "Bola");
        cut.FindAll("tbody tr")[0].Children[1].TextContent.Should().Be("030");
    }

    [Fact]
    public void SortButton_ShouldToggleDirection()
    {
        IRenderedComponent<DataTableComponent<Person>> cut = RenderTable();

        cut.Find("th button").Click();
        Names(cut).Should().Equal("Ada", "Bola", "Chidi");
        cut.Find("th").GetAttribute("aria-sort").Should().Be("ascending");

        cut.Find("th button").Click();
        Names(cut).Should().Equal("Chidi", "Bola", "Ada");
        cut.Find("th").GetAttribute("aria-sort").Should().Be("descending");
    }

    [Fact]
    public void Paging_ShouldSplitRows()
    {
        IRenderedComponent<DataTableComponent<Person>> cut = RenderTable(p => p.Add(c => c.PageSize, 2));
        Names(cut).Should().Equal("Chidi", "Ada");

        cut.Find("[aria-label='Next page']").Click();

        Names(cut).Should().Equal("Bola");
    }

    [Fact]
    public void RowClick_ShouldPassTheItem_ForMouseAndKeyboard()
    {
        List<Person> clicked = [];
        IRenderedComponent<DataTableComponent<Person>> cut = RenderTable(p => p.Add(c => c.OnRowClick, clicked.Add));

        cut.FindAll("tbody tr")[1].Click();
        cut.FindAll("tbody tr")[2].KeyDown(new KeyboardEventArgs { Key = "Enter" });

        clicked.Should().Equal(People[1], People[2]);
    }

    [Fact]
    public void ShouldShowEmptyAndLoadingStates()
    {
        RenderTable(items: []).Find("td").TextContent.Should().Contain("No records found.");
        RenderTable(p => p.Add(c => c.IsLoading, true)).Find("td [role=status]").Should().NotBeNull();
    }

    private static IEnumerable<string> Names(IRenderedComponent<DataTableComponent<Person>> cut)
    {
        return cut.FindAll("tbody tr").Select(row => row.Children[0].TextContent);
    }

    private IRenderedComponent<DataTableComponent<Person>> RenderTable(Action<ComponentParameterCollectionBuilder<DataTableComponent<Person>>>? configure = null, Person[]? items = null)
    {
        RenderFragment columns = builder =>
        {
            builder.OpenComponent<DataTableColumnComponent<Person>>(0);
            builder.AddComponentParameter(1, "Title", "Name");
            builder.AddComponentParameter(2, "Field", (Func<Person, object?>)(person => person.Name));
            builder.AddComponentParameter(3, "IsSortable", true);
            builder.CloseComponent();
            builder.OpenComponent<DataTableColumnComponent<Person>>(4);
            builder.AddComponentParameter(5, "Title", "Age");
            builder.AddComponentParameter(6, "Field", (Func<Person, object?>)(person => person.Age));
            builder.AddComponentParameter(7, "Format", "000");
            builder.CloseComponent();
        };

        return Render<DataTableComponent<Person>>(p =>
        {
            p.Add(c => c.Columns, columns);
            p.Add(c => c.Items, items ?? People);
            configure?.Invoke(p);
        });
    }

    public sealed record Person(string Name, int Age);
}