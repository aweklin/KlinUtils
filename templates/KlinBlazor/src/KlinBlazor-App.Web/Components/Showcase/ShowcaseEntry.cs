namespace KlinBlazor_App.Web.Components.Showcase;

/// <summary>
/// One page of the gallery.
/// </summary>
/// <param name="Slug">The end of its address, as in /components/text-field.</param>
/// <param name="Name">The name people see.</param>
/// <param name="Group">The heading it is listed under.</param>
/// <param name="Summary">What it is for, in one sentence.</param>
/// <param name="Members">The types it shows.</param>
/// <param name="GuideAnchor">Where the library's guide describes it.</param>
/// <param name="Demos">The live examples.</param>
public sealed record ShowcaseEntry(
    string Slug,
    string Name,
    string Group,
    string Summary,
    IReadOnlyList<string> Members,
    string GuideAnchor,
    IReadOnlyList<ShowcaseDemo> Demos)
{
    public Uri GuideUrl => new($"https://github.com/aweklin/KlinUtils/blob/main/src/KlinUtils.Blazor/README.md#{GuideAnchor}");
}