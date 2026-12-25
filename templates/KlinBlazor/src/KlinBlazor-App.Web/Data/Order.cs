namespace KlinBlazor_App.Web.Data;

public sealed record Order
{
    public int Id { get; init; }

    public int CustomerId { get; init; }

    public required string CustomerName { get; init; }

    public DateOnly Date { get; init; }

    public DateOnly DeliveryDate { get; init; }

    public OrderStatus Status { get; init; }

    public IReadOnlyList<OrderLine> Lines { get; init; } = [];

    public string Number => $"ORD-{Id:D4}";

    public decimal Total => Lines.Sum(line => line.Total);
}