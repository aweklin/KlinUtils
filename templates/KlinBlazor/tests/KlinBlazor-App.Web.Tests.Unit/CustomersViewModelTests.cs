using KlinBlazor_App.Web.Components.Pages.Customers;
using KlinBlazor_App.Web.Data;

using NSubstitute;

namespace KlinBlazor_App.Web.Tests.Unit;

public sealed class CustomersViewModelTests
{
    private readonly ICustomerService _customers = Substitute.For<ICustomerService>();
    private readonly CustomersViewModel _viewModel;

    public CustomersViewModelTests()
    {
        _customers.GetAllAsync().Returns(
        [
            new Customer { Id = 1, Name = "Badagry Books", Email = "books@example.com", City = "Lagos", Status = CustomerStatus.Active },
            new Customer { Id = 2, Name = "Yola Solar", Email = "solar@example.com", City = "Abuja", Status = CustomerStatus.Dormant },
        ]);
        _viewModel = new CustomersViewModel(_customers);
    }

    [Fact]
    public async Task LoadAsync_ShowsEveryone()
    {
        await _viewModel.LoadAsync();

        Assert.False(_viewModel.IsLoading);
        Assert.False(_viewModel.IsFiltered);
        Assert.Equal(2, _viewModel.Matches.Count);
    }

    [Theory]
    [InlineData("books", "", 1)]
    [InlineData("ABUJA", "", 2)]
    [InlineData(" solar@ ", "", 2)]
    [InlineData("", "Active", 1)]
    public async Task Filter_MatchesTextAndStatus(string text, string status, int expectedId)
    {
        await _viewModel.LoadAsync();

        _viewModel.Filter(text, status);

        Assert.Equal(expectedId, Assert.Single(_viewModel.Matches).Id);
    }

    [Fact]
    public async Task Filter_GoesBackToTheFirstPage()
    {
        await _viewModel.LoadAsync();
        _viewModel.CurrentPage = 3;

        _viewModel.Filter("nobody", string.Empty);

        Assert.Empty(_viewModel.Matches);
        Assert.Equal(1, _viewModel.CurrentPage);
    }
}