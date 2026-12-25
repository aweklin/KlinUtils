using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data.Sample;

internal sealed class InMemoryOrderService : IOrderService
{
    private readonly Lock _lock = new();
    private readonly List<Order> _orders;

    public InMemoryOrderService(TimeProvider timeProvider)
    {
        _orders = SampleData.Orders(DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime));
    }

    public IReadOnlyList<Product> Products => SampleData.Products;

    public Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Snapshot(_ => true));
    }

    public Task<IReadOnlyList<Order>> GetForCustomerAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Snapshot(order => order.CustomerId == customerId));
    }

    public Task<PagedList<Order>> SearchAsync(OrderQuery query, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Order> matches = Snapshot(order =>
            (query.Statuses.Count == 0 || query.Statuses.Contains(order.Status))
            && (query.From is null || order.Date >= query.From)
            && (query.To is null || order.Date <= query.To)
            && (order.Number.Contains(query.Text, StringComparison.OrdinalIgnoreCase)
                || order.CustomerName.Contains(query.Text, StringComparison.OrdinalIgnoreCase)));

        Order[] page = [.. matches.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)];
        return Task.FromResult(new PagedList<Order>(page, matches.Count));
    }

    public Task<Result<Order, Failure>> CreateAsync(Order order, CancellationToken cancellationToken = default)
    {
        if (order.Lines.Count == 0)
        {
            return Task.FromResult<Result<Order, Failure>>(new ValidationError("Add at least one product."));
        }

        lock (_lock)
        {
            Order created = order with { Id = _orders.Max(existing => existing.Id) + 1 };
            _orders.Add(created);
            return Task.FromResult<Result<Order, Failure>>(created);
        }
    }

    public Task<Result<Order, Failure>> SetStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            int index = _orders.FindIndex(order => order.Id == id);
            if (index < 0)
            {
                return Task.FromResult<Result<Order, Failure>>(new NotFoundError($"Order {id} does not exist."));
            }

            _orders[index] = _orders[index] with { Status = status };
            return Task.FromResult<Result<Order, Failure>>(_orders[index]);
        }
    }

    private IReadOnlyList<Order> Snapshot(Func<Order, bool> predicate)
    {
        lock (_lock)
        {
            return [.. _orders.Where(predicate).OrderByDescending(order => order.Date).ThenByDescending(order => order.Id)];
        }
    }
}