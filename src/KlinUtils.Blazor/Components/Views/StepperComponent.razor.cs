using Microsoft.AspNetCore.Components;

namespace KlinUtils.Blazor.Components.Views;

/// <summary>
/// Shows progress through a process with several steps, such as a checkout.
/// </summary>
public sealed partial class StepperComponent : ComponentBase
{
    [Parameter]
    public IReadOnlyList<StepItem> Steps { get; set; } = [];

    /// <summary>
    /// Gets or sets the current step, counted from 0. Set it to the number of steps to mark them all as done.
    /// </summary>
    [Parameter]
    public int CurrentStep { get; set; }

    [Parameter]
    public EventCallback<int> CurrentStepChanged { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user can click a completed step to go back to it.
    /// </summary>
    [Parameter]
    public bool CanSelectCompleted { get; set; }

    [Parameter]
    public string CompletedLabel { get; set; } = "Completed:";

    [Parameter]
    public string CssClass { get; set; } = "flex w-full flex-col gap-4 sm:flex-row";

    private Task SelectAsync(int step)
    {
        CurrentStep = step;
        return CurrentStepChanged.InvokeAsync(step);
    }
}