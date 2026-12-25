using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

using FluentAssertions;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Tests.Unit.Templates;

/// <summary>
/// Keeps the KlinBlazor template in step with the library.
/// </summary>
public sealed partial class KlinBlazorTemplateTests
{
    [Fact]
    public void Gallery_ShouldShowEveryPublicComponent()
    {
        string catalog = Read("templates/KlinBlazor/src/KlinBlazor-App.Web/Components/Showcase/ShowcaseCatalog.cs");
        IEnumerable<string> components = typeof(ButtonComponent).Assembly.GetExportedTypes()
            .Where(type => typeof(IComponent).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(type => type.Name.Split('`')[0])
            .Where(name => name.EndsWith("Component", StringComparison.Ordinal));

        components.Where(name => !catalog.Contains($"\"{name}\"", StringComparison.Ordinal))
            .Should().BeEmpty("each component needs an entry in ShowcaseCatalog and a demo");
    }

    [Theory]
    [InlineData("KlinUtils.Blazor")]
    [InlineData("KlinUtils.Common")]
    public void Template_ShouldUseTheCurrentVersion(string package)
    {
        string current = VersionPattern().Match(Read($"src/{package}/{package}.csproj")).Groups[1].Value;

        Read("templates/KlinBlazor/Directory.Packages.props")
            .Should().Contain($"Include=\"{package}\" Version=\"{current}\"");
    }

    private static string Read(string path)
    {
        return File.ReadAllText(Path.Combine(Path.GetDirectoryName(ThisFile())!, "../../..", path));
    }

    private static string ThisFile([CallerFilePath] string path = "")
    {
        return path;
    }

    [GeneratedRegex("<Version>(.+?)</Version>")]
    private static partial Regex VersionPattern();
}