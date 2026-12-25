using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed class CustomersViewModel(ICustomerService customers) : ViewModelBase
{
    private IReadOnlyList<Customer> _all = [];

    public bool IsLoading { get; private set; } = true;

    public string Text { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the name of the status to show, or an empty string for all of them.
    /// </summary>
    public string Status { get; private set; } = string.Empty;

    public int CurrentPage { get; set; } = 1;

    public bool IsFiltered => Text.Length > 0 || Status.Length > 0;

    public IReadOnlyList<Customer> Matches { get; private set; } = [];

    public async Task LoadAsync()
    {
        _all = await customers.GetAllAsync();
        Filter(Text, Status);
        IsLoading = false;
    }

    public void Filter(string text, string status)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(status);

        Text = text.Trim();
        Status = status;
        CurrentPage = 1;
        Matches =
        [
            .. _all.Where(customer =>
                (Status.Length == 0 || customer.Status.ToString() == Status)
                && (customer.Name.Contains(Text, StringComparison.OrdinalIgnoreCase)
                    || customer.Email.Contains(Text, StringComparison.OrdinalIgnoreCase)
                    || customer.City.Contains(Text, StringComparison.OrdinalIgnoreCase))),
        ];
    }
}