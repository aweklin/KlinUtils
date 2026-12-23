using System.Globalization;

using KlinUtils.Blazor.Internal;

using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Collects or shows a star rating.
/// </summary>
public sealed partial class RatingComponent : InputComponentBase<int>
{
    private readonly string _name = Aria.NewId("rating");

    [Parameter]
    public int Max { get; set; } = 5;

    [Parameter]
    public bool IsReadOnly { get; set; }

    [Parameter]
    public string Label { get; set; } = "Rating";

    /// <summary>
    /// Gets or sets the screen reader text for a rating. {0} is the rating and {1} the maximum.
    /// </summary>
    [Parameter]
    public string ValueText { get; set; } = "{0} out of {1}";

    [Parameter]
    public string CssClass { get; set; } = string.Empty;

    private string Describe(int rating)
    {
        return string.Format(CultureInfo.CurrentCulture, ValueText, rating, Max);
    }

    private string StarClass(int rating)
    {
        return rating <= Value ? "text-yellow-500" : "text-gray-300";
    }
}