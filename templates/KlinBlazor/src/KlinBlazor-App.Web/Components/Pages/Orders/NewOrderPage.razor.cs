using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Orders;

public sealed partial class NewOrderPage : ComponentBase
{
    private readonly BreadcrumbItem[] _trail = [new("Orders", "/orders")];
    private readonly StepItem[] _steps = [new("Customer"), new("Products"), new("Delivery"), new("Review")];

    [SupplyParameterFromQuery(Name = "customer")]
    private int? CustomerId { get; set; }

    [Inject]
    private NewOrderViewModel ViewModel { get; set; } = null!;

    [Inject]
    private NavigationManager Navigation { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    private IEnumerable<SelectItem> Products =>
        ViewModel.Products.Select(product => new SelectItem(product.Code, $"{product.Name}, {Format.Money(product.Price)}"));

    protected override Task OnInitializedAsync()
    {
        return ViewModel.StartAsync(CustomerId);
    }

    private async Task CreateAsync()
    {
        Order? order = await ViewModel.CreateAsync();
        if (order is not null)
        {
            Toasts.ShowSuccess($"{order.Number} for {order.CustomerName} was created.");
            Navigation.NavigateTo("/orders");
        }
    }
}