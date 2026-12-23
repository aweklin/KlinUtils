using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Groups related content in a box, with an optional image, header and footer.
/// </summary>
public sealed partial class CardComponent : ComponentBase
{
    [Parameter]
    public string? Title { get; set; }

    [Parameter]
    public string? Subtitle { get; set; }

    [Parameter]
    public Uri? ImageUrl { get; set; }

    [Parameter]
    public string ImageAlt { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets custom header content, shown instead of the title and subtitle.
    /// </summary>
    [Parameter]
    public RenderFragment? HeaderContent { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public RenderFragment? FooterContent { get; set; }

    [Parameter]
    public string CssClass { get; set; } = "overflow-hidden rounded-lg border border-gray-200 bg-white text-left shadow-sm";

    [Parameter]
    public string BodyCssClass { get; set; } = "p-4 text-gray-700";

    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }
}