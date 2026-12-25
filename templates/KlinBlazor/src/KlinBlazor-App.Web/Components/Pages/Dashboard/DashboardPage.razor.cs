using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Dashboard;

public sealed partial class DashboardPage : ComponentBase
{
    [Inject]
    private DashboardViewModel ViewModel { get; set; } = null!;

    protected override Task OnInitializedAsync()
    {
        return ViewModel.LoadAsync();
    }
}