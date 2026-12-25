using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed partial class CustomerEditorPage : ComponentBase
{
    private readonly BreadcrumbItem[] _trail = [new("Customers", "/customers")];

    private readonly SelectItem[] _cities =
    [
        .. new[] { "Abuja", "Benin City", "Calabar", "Enugu", "Ibadan", "Jos", "Kaduna", "Kano", "Lagos", "Port Harcourt", "Uyo", "Warri" }
            .Select(city => new SelectItem(city, city)),
    ];

    private readonly SelectItem[] _interests =
        [.. new[] { "Hardware", "Software", "Training", "Support" }.Select(name => new SelectItem(name, name))];

    private readonly SelectItem[] _statuses = [.. Enum.GetNames<CustomerStatus>().Select(name => new SelectItem(name, name))];

    [Parameter]
    public int? Id { get; set; }

    [Inject]
    private CustomerEditorViewModel ViewModel { get; set; } = null!;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    protected override Task OnParametersSetAsync()
    {
        return ViewModel.LoadAsync(Id);
    }

    private async Task SaveAsync()
    {
        Customer? saved = await ViewModel.SaveAsync();
        if (saved is not null)
        {
            Toasts.ShowSuccess($"{saved.Name} was saved.");
            Navigation.NavigateTo($"/customers/{saved.Id}");
        }
    }
}