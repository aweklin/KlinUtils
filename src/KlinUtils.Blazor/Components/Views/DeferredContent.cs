using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Renders its content after the components placed before it, so that they can register with their parent first.
/// Used inside the tabs and data table components.
/// </summary>
public sealed class DeferredContent : ComponentBase
{
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.AddContent(0, ChildContent);
    }
}