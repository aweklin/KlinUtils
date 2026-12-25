using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed class CustomerDetailsViewModel(ICustomerService customers, IOrderService orders) : ViewModelBase
{
    public bool IsLoading { get; private set; } = true;

    public Customer? Customer { get; private set; }

    public IReadOnlyList<Order> Orders { get; private set; } = [];

    public decimal TotalSpent => Orders.Where(order => order.Status != OrderStatus.Cancelled).Sum(order => order.Total);

    /// <summary>
    /// Gets what happened with this customer, newest first.
    /// </summary>
    public IReadOnlyList<TimelineItem> Activity { get; private set; } = [];

    public async Task LoadAsync(int id)
    {
        IsLoading = true;
        Result<Customer, Failure> result = await customers.GetAsync(id);
        Customer = result.HasError ? null : result.SuccessValue;
        if (Customer is not null)
        {
            Orders = await orders.GetForCustomerAsync(id);
            Activity =
            [
                .. Orders.Take(8).Select(order => new TimelineItem(
                    $"{order.Number}: {order.Status}",
                    Format.Money(order.Total),
                    Format.Date(order.Date),
                    StatusTone.For(order.Status))),
                new TimelineItem("Became a customer", Time: Format.Date(Customer.Since)),
            ];
        }

        IsLoading = false;
    }

    public async Task<bool> DeleteAsync()
    {
        Result<Customer, Failure> result = await customers.DeleteAsync(Customer!.Id);
        if (result.HasError)
        {
            UpdateResponse(result.FailureValue);
        }

        return !result.HasError;
    }
}