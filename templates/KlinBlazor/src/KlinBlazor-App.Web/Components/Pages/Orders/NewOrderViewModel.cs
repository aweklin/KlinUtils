using System.Globalization;

using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Blazor.Components.Views;
using KlinUtils.Common.Enums;
using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Orders;

public sealed class NewOrderViewModel(ICustomerService customers, IOrderService orders, TimeProvider timeProvider) : ViewModelBase
{
    public const int LastStep = 3;

    private readonly List<OrderLine> _lines = [];

    public int Step { get; set; }

    public int CustomerId { get; set; }

    public string? CustomerName { get; private set; }

    public string ProductCode { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    public DateOnly DeliveryDate { get; set; }

    public IReadOnlyList<Product> Products => orders.Products;

    public IReadOnlyList<OrderLine> Lines => [.. _lines];

    public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

    public async Task StartAsync(int? customerId)
    {
        DeliveryDate = Today.AddDays(7);
        if (customerId is not null)
        {
            CustomerId = customerId.Value;
            await FindCustomerNameAsync();
        }
    }

    public async Task<IEnumerable<SelectItem>> FindCustomersAsync(string text, CancellationToken cancellationToken)
    {
        IReadOnlyList<Customer> all = await customers.GetAllAsync(cancellationToken);
        return all
            .Where(customer => customer.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Select(customer => new SelectItem(customer.Id.ToString(CultureInfo.InvariantCulture), customer.Name));
    }

    public void AddLine()
    {
        ResetResponse();
        Product? product = Products.FirstOrDefault(candidate => candidate.Code == ProductCode);
        if (product is null || Quantity < 1)
        {
            UpdateResponse(AlertType.Error, product is null ? "Choose a product to add." : "Enter a quantity of 1 or more.");
            return;
        }

        int existing = _lines.FindIndex(line => line.Product == product.Name);
        if (existing >= 0)
        {
            _lines[existing] = _lines[existing] with { Quantity = _lines[existing].Quantity + Quantity };
        }
        else
        {
            _lines.Add(new OrderLine(product.Name, Quantity, product.Price));
        }

        ProductCode = string.Empty;
        Quantity = 1;
    }

    public void RemoveLine(OrderLine line)
    {
        _lines.Remove(line);
    }

    /// <summary>
    /// Checks the current step and moves to the next one if it is complete.
    /// </summary>
    /// <returns>A task that ends when the step has been checked.</returns>
    public async Task NextAsync()
    {
        ResetResponse();
        if (Step == 0)
        {
            await FindCustomerNameAsync();
        }

        string? problem = Step switch
        {
            0 when CustomerName is null => "Choose a customer from the list.",
            1 when _lines.Count == 0 => "Add at least one product.",
            2 when DeliveryDate < Today => "Choose a delivery date from today on.",
            _ => null,
        };
        if (problem is null)
        {
            Step++;
        }
        else
        {
            UpdateResponse(AlertType.Error, problem);
        }
    }

    public void Back()
    {
        ResetResponse();
        Step--;
    }

    public async Task<Order?> CreateAsync()
    {
        Result<Order, Failure> result = await orders.CreateAsync(new Order
        {
            CustomerId = CustomerId,
            CustomerName = CustomerName!,
            Date = Today,
            DeliveryDate = DeliveryDate,
            Status = OrderStatus.Pending,
            Lines = Lines,
        });
        if (result.HasError)
        {
            UpdateResponse(result.FailureValue);
            return null;
        }

        return result.SuccessValue;
    }

    private async Task FindCustomerNameAsync()
    {
        Result<Customer, Failure> result = await customers.GetAsync(CustomerId);
        CustomerName = result.HasError ? null : result.SuccessValue.Name;
    }
}