using System.Globalization;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// A person's picture, or their initials when there is no picture or it fails to load.
/// </summary>
public sealed partial class AvatarComponent : ComponentBase
{
    private Uri? _failedUrl;

    [Parameter]
    public string Name { get; set; } = string.Empty;

    [Parameter]
    public Uri? ImageUrl { get; set; }

    [Parameter]
    public ComponentSize Size { get; set; }

    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    private string SizeClass =>
        Size switch
        {
            ComponentSize.Small => "h-8 w-8 text-xs",
            ComponentSize.Large => "h-16 w-16 text-xl",
            _ => "h-10 w-10 text-sm",
        };

    private string Initials
    {
        get
        {
            string[] words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            string initials = words.Length switch
            {
                0 => "?",
                1 => StringInfo.GetNextTextElement(words[0]),
                _ => StringInfo.GetNextTextElement(words[0]) + StringInfo.GetNextTextElement(words[^1]),
            };

            return initials.ToUpper(CultureInfo.CurrentCulture);
        }
    }

    private void OnImageError()
    {
        _failedUrl = ImageUrl;
    }
}