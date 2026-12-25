using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Blazor.Services.Toasts;

using Microsoft.AspNetCore.Components;

namespace KlinBlazor_App.Web.Components.Pages.Orders;

public sealed partial class OrdersPage : ComponentBase
{
    private readonly SelectItem[] _statuses = [.. Enum.GetNames<OrderStatus>().Select(name => new SelectItem(name, name))];
    private ConfirmDialogComponent? _confirm;
    private bool _areFiltersOpen;
    private IReadOnlyList<OrderStatus> _draftStatuses = [];
    private DateOnly? _draftFrom;
    private DateOnly? _draftTo;

    [Inject]
    private OrdersViewModel ViewModel { get; set; } = null!;

    [Inject]
    private IToastService Toasts { get; set; } = null!;

    private string DateRangeText => (ViewModel.Query.From, ViewModel.Query.To) switch
    {
        ({ } from, { } to) => $"{Format.Date(from)} to {Format.Date(to)}",
        ({ } from, null) => $"From {Format.Date(from)}",
        (null, { } to) => $"Until {Format.Date(to)}",
        _ => string.Empty,
    };

    private string ResultText
    {
        get
        {
            int first = ((ViewModel.Query.Page - 1) * ViewModel.Query.PageSize) + 1;
            return $"{first} to {first + ViewModel.Results.Items.Count - 1} of {ViewModel.Results.TotalItems}";
        }
    }

    protected override Task OnInitializedAsync()
    {
        return SearchAsync(new OrderQuery());
    }

    private Task SearchAsync(OrderQuery query, bool keepPage = false)
    {
        return ViewModel.SearchAsync(keepPage ? query : query with { Page = 1 });
    }

    private void OpenFilters()
    {
        _draftStatuses = ViewModel.Query.Statuses;
        _draftFrom = ViewModel.Query.From;
        _draftTo = ViewModel.Query.To;
        _areFiltersOpen = true;
    }

    private Task ApplyFiltersAsync()
    {
        _areFiltersOpen = false;
        return SearchAsync(ViewModel.Query with { Statuses = _draftStatuses, From = _draftFrom, To = _draftTo });
    }

    private async Task SetStatusAsync(OrderStatus status)
    {
        if (await ViewModel.SetStatusAsync(status))
        {
            Toasts.ShowSuccess($"{ViewModel.Selected!.Number} is now marked as {status}.");
        }
    }

    private async Task CancelOrderAsync()
    {
        if (await _confirm!.ShowAsync($"{ViewModel.Selected!.Number} for {ViewModel.Selected.CustomerName} will not be shipped."))
        {
            await SetStatusAsync(OrderStatus.Cancelled);
        }
    }
}