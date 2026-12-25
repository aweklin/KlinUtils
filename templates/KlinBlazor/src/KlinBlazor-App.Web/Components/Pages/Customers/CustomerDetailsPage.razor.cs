using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed partial class CustomerDetailsPage : ComponentBase
{
    private readonly BreadcrumbItem[] _trail = [new("Customers", "/customers")];
    private ConfirmDialogComponent? _confirm;
    private string? _tab = "details";

    [Parameter]
    public int Id { get; set; }

    [Inject]
    private CustomerDetailsViewModel ViewModel { get; set; } = null!;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    protected override Task OnParametersSetAsync()
    {
        return ViewModel.LoadAsync(Id);
    }

    private async Task DeleteAsync()
    {
        string name = ViewModel.Customer!.Name;
        if (await _confirm!.ShowAsync($"{name} will be removed for good. Their past orders stay.") && await ViewModel.DeleteAsync())
        {
            Toasts.ShowSuccess($"{name} was deleted.");
            Navigation.NavigateTo("/customers");
        }
    }
}