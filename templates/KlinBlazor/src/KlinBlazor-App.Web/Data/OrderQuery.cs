namespace KlinBlazor_App.Web.Data;

public sealed record OrderQuery
{
    public string Text { get; init; } = string.Empty;

    public IReadOnlyList<OrderStatus> Statuses { get; init; } = [];

    public DateOnly? From { get; init; }

    public DateOnly? To { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}