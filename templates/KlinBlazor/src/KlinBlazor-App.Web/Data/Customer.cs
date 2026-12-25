namespace KlinBlazor_App.Web.Data;

public sealed record Customer
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public required string Email { get; init; }

    public string Phone { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public CustomerStatus Status { get; init; }

    public DateOnly Since { get; init; }

    public decimal CreditLimit { get; init; }

    public int Satisfaction { get; init; }

    public string Notes { get; init; } = string.Empty;

    public IReadOnlyList<string> Interests { get; init; } = [];
}