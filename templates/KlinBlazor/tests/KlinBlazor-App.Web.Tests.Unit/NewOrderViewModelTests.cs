using KlinBlazor_App.Web.Components.Pages.Orders;
using KlinBlazor_App.Web.Data;
using KlinBlazor_App.Web.Data.Sample;

namespace KlinBlazor_App.Web.Tests.Unit;

public sealed class NewOrderViewModelTests
{
    private readonly InMemoryOrderService _orders = new(TimeProvider.System);
    private readonly NewOrderViewModel _viewModel;

    public NewOrderViewModelTests()
    {
        _viewModel = new NewOrderViewModel(new InMemoryCustomerService(TimeProvider.System), _orders, TimeProvider.System);
    }

    [Fact]
    public async Task NextAsync_StaysUntilACustomerIsChosen()
    {
        await _viewModel.StartAsync(null);

        await _viewModel.NextAsync();

        Assert.Equal(0, _viewModel.Step);
        Assert.True(_viewModel.HasError);
    }

    [Fact]
    public void AddLine_AddsToAProductThatIsAlreadyThere()
    {
        AddFirstProduct(2);
        AddFirstProduct(3);

        Assert.Equal(5, Assert.Single(_viewModel.Lines).Quantity);
    }

    [Fact]
    public void AddLine_RefusesAQuantityBelowOne()
    {
        AddFirstProduct(0);

        Assert.Empty(_viewModel.Lines);
        Assert.True(_viewModel.HasError);
    }

    [Fact]
    public async Task NextAsync_RefusesADeliveryInThePast()
    {
        await _viewModel.StartAsync(1);
        AddFirstProduct(1);
        await _viewModel.NextAsync();
        await _viewModel.NextAsync();
        _viewModel.DeliveryDate = _viewModel.Today.AddDays(-1);

        await _viewModel.NextAsync();

        Assert.Equal(2, _viewModel.Step);
        Assert.True(_viewModel.HasError);
    }

    [Fact]
    public async Task CreateAsync_SavesTheOrder()
    {
        await _viewModel.StartAsync(1);
        AddFirstProduct(2);
        while (_viewModel.Step < NewOrderViewModel.LastStep)
        {
            await _viewModel.NextAsync();
            Assert.False(_viewModel.HasError);
        }

        Order? order = await _viewModel.CreateAsync();

        Assert.NotNull(order);
        Assert.Equal(_viewModel.Products[0].Price * 2, order.Total);
        Assert.Contains(order, await _orders.GetForCustomerAsync(1));
    }

    private void AddFirstProduct(int quantity)
    {
        _viewModel.ProductCode = _viewModel.Products[0].Code;
        _viewModel.Quantity = quantity;
        _viewModel.AddLine();
    }
}