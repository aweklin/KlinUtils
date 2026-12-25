using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed partial class CustomersPage : ComponentBase
{
    private readonly SelectItem[] _statuses =
    [
        new(string.Empty, "Every status"),
        .. Enum.GetNames<CustomerStatus>().Select(name => new SelectItem(name, name)),
    ];

    [Inject]
    private CustomersViewModel ViewModel { get; set; } = null!;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    protected override Task OnInitializedAsync()
    {
        return ViewModel.LoadAsync();
    }

    private void Open(Customer customer)
    {
        Navigation.NavigateTo($"/customers/{customer.Id}");
    }
}