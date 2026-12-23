using Bunit;

using KlinUtils.Blazor.Internal;

namespace KlinUtils.Blazor.Tests.Unit.Components.Views;

/// <summary>
/// A test context for components that load the library's script.
/// </summary>
public abstract class ScriptedComponentContext : BunitContext
{
    protected ScriptedComponentContext()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Module = JSInterop.SetupModule(ScriptModule.Path);
        Module.Mode = JSRuntimeMode.Loose;
    }

    protected BunitJSModuleInterop Module { get; }
}