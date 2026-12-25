namespace KlinBlazor_App.Web.Components.Pages.Auth;

/// <summary>
/// An account from the DemoUsers section of appsettings.Development.json.
/// </summary>
internal sealed record DemoUser
{
    public required string Name { get; init; }

    public required string Email { get; init; }

    public required string Password { get; init; }

    public required string Role { get; init; }
}