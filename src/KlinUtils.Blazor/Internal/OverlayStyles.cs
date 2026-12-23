using KlinUtils.Blazor.Components.Views;

namespace KlinUtils.Blazor.Internal;

internal static class OverlayStyles
{
    public static string Position(OverlayPlacement placement)
    {
        return placement switch
        {
            OverlayPlacement.BottomEnd => "right-0 top-full mt-1",
            OverlayPlacement.TopStart => "bottom-full left-0 mb-1",
            OverlayPlacement.TopEnd => "bottom-full right-0 mb-1",
            _ => "left-0 top-full mt-1",
        };
    }
}