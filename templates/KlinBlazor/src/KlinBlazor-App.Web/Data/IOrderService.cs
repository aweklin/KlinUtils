using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data;

public interface IOrderService
{
    IReadOnlyList<Product> Products { get; }

    Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Order>> GetForCustomerAsync(int customerId, CancellationToken cancellationToken = default);

    Task<PagedList<Order>> SearchAsync(OrderQuery query, CancellationToken cancellationToken = default);

    Task<Result<Order, Failure>> CreateAsync(Order order, CancellationToken cancellationToken = default);

    Task<Result<Order, Failure>> SetStatusAsync(int id, OrderStatus status, CancellationToken cancellationToken = default);
}