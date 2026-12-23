using System.Diagnostics.CodeAnalysis;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace KlinUtils.Blazor.Providers.Navigation;

[SuppressMessage(
    "Usage",
    "BL0016:JS interop calls should be guarded",
    Justification = "Interop failures are deliberately passed on, so the caller decides how to handle them.")]
internal sealed class NavigationProvider(
    NavigationManager navigationManager,
    IJSRuntime jSRuntime) : INavigationProvider
{
    private readonly IJSRuntime _jSRuntime =
        jSRuntime ?? throw new ArgumentNullException(nameof(jSRuntime));

    public NavigationManager NavigationManager { get; } =
        navigationManager ?? throw new ArgumentNullException(nameof(navigationManager));

    public string BaseUrl => NavigationManager.BaseUri;

    public string Uri => NavigationManager.Uri;

    public ReadOnlySpan<char> RelativePath => NavigationManager.ToBaseRelativePath(NavigationManager.Uri);

    public string ToAbsoluteUrl(string relativeUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativeUrl);

        return string.Concat(BaseUrl, relativeUrl.AsSpan().TrimStart('/'));
    }

    public void NavigateTo(string route, bool isInternalUrl = true)
    {
        NavigateTo(route, isInternalUrl, false, false);
    }

    public void NavigateTo(string route, NavigationOptions navigationOptions)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route);

        NavigationManager.NavigateTo(route, navigationOptions);
    }

    public void NavigateTo(string route, bool isInternalUrl = true, bool forceLoad = false, bool replace = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route);

        if (isInternalUrl)
        {
            NavigationManager.NavigateTo(ToAbsoluteUrl(route), forceLoad, replace);
        }
        else
        {
            NavigationManager.NavigateTo(route, forceLoad, replace);
        }
    }

    public ValueTask BackAsync(CancellationToken cancellationToken = default)
    {
        return _jSRuntime.InvokeVoidAsync("history.back", cancellationToken);
    }

    public ValueTask ForwardAsync(CancellationToken cancellationToken = default)
    {
        return _jSRuntime.InvokeVoidAsync("history.forward", cancellationToken);
    }

    public ValueTask GotoAsync(int delta, CancellationToken cancellationToken = default)
    {
        return _jSRuntime.InvokeVoidAsync("history.go", cancellationToken, delta);
    }

    public ValueTask RefreshAsync(CancellationToken cancellationToken = default)
    {
        return _jSRuntime.InvokeVoidAsync("window.location.reload", cancellationToken);
    }
}