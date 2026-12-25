using System.Globalization;

using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Components.Charts;
using KlinBlazor_App.Web.Data;

namespace KlinBlazor_App.Web.Components.Pages.Dashboard;

public sealed class DashboardViewModel(ICustomerService customers, IOrderService orders, TimeProvider timeProvider) : ViewModelBase
{
    private const int MonthsShown = 12;

    public bool IsLoading { get; private set; } = true;

    public decimal RevenueThisMonth { get; private set; }

    public string RevenueNote { get; private set; } = string.Empty;

    public int OrdersThisMonth { get; private set; }

    public int WaitingToShip { get; private set; }

    public int ActiveCustomers { get; private set; }

    public int TotalCustomers { get; private set; }

    public IReadOnlyList<BarChartItem> RevenueByMonth { get; private set; } = [];

    public IReadOnlyList<BarChartItem> RevenueByProduct { get; private set; } = [];

    public IReadOnlyList<Order> RecentOrders { get; private set; } = [];

    public async Task LoadAsync()
    {
        IReadOnlyList<Order> all = await orders.GetAllAsync();
        IReadOnlyList<Customer> everyone = await customers.GetAllAsync();

        DateTime now = timeProvider.GetLocalNow().DateTime;
        DateOnly thisMonth = new(now.Year, now.Month, 1);
        Order[] sold = [.. all.Where(order => order.Status != OrderStatus.Cancelled)];

        RevenueThisMonth = Revenue(sold, thisMonth);
        RevenueNote = $"{Format.ShortMoney(Revenue(sold, thisMonth.AddMonths(-1)))} in all of {thisMonth.AddMonths(-1).ToString("MMMM", CultureInfo.CurrentCulture)}";
        OrdersThisMonth = sold.Count(order => order.Date >= thisMonth);
        WaitingToShip = all.Count(order => order.Status == OrderStatus.Pending);
        TotalCustomers = everyone.Count;
        ActiveCustomers = everyone.Count(customer => customer.Status == CustomerStatus.Active);

        RevenueByMonth =
        [
            .. Enumerable.Range(1 - MonthsShown, MonthsShown).Select(offset =>
            {
                DateOnly month = thisMonth.AddMonths(offset);
                decimal amount = Revenue(sold, month);
                return new BarChartItem(month.ToString("MMM yyyy", CultureInfo.CurrentCulture), amount, Format.Money(amount));
            }),
        ];
        RevenueByProduct =
        [
            .. sold.SelectMany(order => order.Lines)
                .GroupBy(line => line.Product)
                .Select(group => new BarChartItem(group.Key, group.Sum(line => line.Total), Format.ShortMoney(group.Sum(line => line.Total))))
                .OrderByDescending(item => item.Value),
        ];
        RecentOrders = [.. all.Take(6)];
        IsLoading = false;
    }

    private static decimal Revenue(IEnumerable<Order> orders, DateOnly month)
    {
        return orders.Where(order => order.Date >= month && order.Date < month.AddMonths(1)).Sum(order => order.Total);
    }
}