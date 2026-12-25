using System.Reflection;

namespace KlinBlazor_App.Web.Components.Showcase;

/// <summary>
/// A live example, and the source it was built from.
/// </summary>
public sealed record ShowcaseDemo(Type Component, string? Title = null)
{
    public string Source { get; } = ReadSource(Component);

    private static string ReadSource(Type component)
    {
        ArgumentNullException.ThrowIfNull(component);
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"demo:{component.Name}")
            ?? throw new InvalidOperationException($"The source of {component.Name} is not embedded. Demos belong in Components/Showcase/Demos.");
        using StreamReader reader = new(stream);
        return reader.ReadToEnd().TrimEnd();
    }
}