using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Orders;

/// <summary>
/// Loads one page of orders at a time, as you would from a database or an API.
/// </summary>
public sealed class OrdersViewModel(IOrderService orders) : ViewModelBase
{
    public OrderQuery Query { get; private set; } = new();

    public bool IsLoading { get; private set; } = true;

    public PagedList<Order> Results { get; private set; } = new([], 0);

    public Order? Selected { get; private set; }

    public bool IsFiltered => Query.Statuses.Count > 0 || Query.From is not null || Query.To is not null;

    public async Task SearchAsync(OrderQuery query)
    {
        Query = query;
        IsLoading = true;
        Results = await orders.SearchAsync(query);
        IsLoading = false;
    }

    public void Select(Order? order)
    {
        ResetResponse();
        Selected = order;
    }

    public async Task<bool> SetStatusAsync(OrderStatus status)
    {
        Result<Order, Failure> result = await orders.SetStatusAsync(Selected!.Id, status);
        if (result.HasError)
        {
            UpdateResponse(result.FailureValue);
            return false;
        }

        Selected = result.SuccessValue;
        await SearchAsync(Query);
        return true;
    }
}