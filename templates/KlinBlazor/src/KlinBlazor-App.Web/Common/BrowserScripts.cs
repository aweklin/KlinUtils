using Microsoft.JSInterop;

namespace KlinBlazor_App.Web.Common;

/// <summary>
/// The functions in wwwroot/js/app.js.
/// </summary>
/// <param name="js">Runs scripts in the browser.</param>
public sealed class BrowserScripts(IJSRuntime js)
{
    /// <summary>
    /// Reads the saved theme.
    /// </summary>
    /// <returns>Either system, light or dark.</returns>
    public async Task<string> GetThemeAsync()
    {
        try
        {
            return await js.InvokeAsync<string>("app.getTheme");
        }
        catch (JSDisconnectedException)
        {
            return "system";
        }
    }

    public Task SetThemeAsync(string theme)
    {
        return RunAsync("app.setTheme", theme);
    }

    public Task ToggleThemeAsync()
    {
        return RunAsync("app.toggleTheme");
    }

    public Task SubmitFormAsync(string formId)
    {
        return RunAsync("app.submitForm", formId);
    }

    private async Task RunAsync(string function, params object?[] arguments)
    {
        try
        {
            await js.InvokeVoidAsync(function, arguments);
        }
        catch (JSDisconnectedException)
        {
            // The visitor has left the page, so there is nothing to update.
        }
    }
}