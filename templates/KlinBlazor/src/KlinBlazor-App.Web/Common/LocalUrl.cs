namespace KlinBlazor_App.Web.Common;

/// <summary>
/// Guards redirects against addresses that lead to another site.
/// </summary>
public static class LocalUrl
{
    public static string OrHome(string? url)
    {
        return IsLocal(url) ? url! : "/";
    }

    private static bool IsLocal(string? url)
    {
        return url is ['/', ..]
            && url is not ['/', '/' or '\\', ..]
            && !url.Any(char.IsControl);
    }
}