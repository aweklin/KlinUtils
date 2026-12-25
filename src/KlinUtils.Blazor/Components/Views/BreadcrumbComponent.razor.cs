using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows where the current page sits in the app. The last item is treated as the current page.
/// </summary>
public sealed partial class BreadcrumbComponent : ComponentBase
{
    [Parameter]
    public IReadOnlyList<BreadcrumbItem> Items { get; set; } = [];

    [Parameter]
    public string Separator { get; set; } = "/";

    [Parameter]
    public string AriaLabel { get; set; } = "Breadcrumb";

    [Parameter]
    public string CssClass { get; set; } = "text-sm text-gray-600";
}