namespace KlinBlazor_App.Web.Data;

public sealed record TeamMember
{
    public int Id { get; init; }

    public required string Name { get; init; }

    public required string Email { get; init; }

    public required string Role { get; init; }

    public bool IsActive { get; init; } = true;
}