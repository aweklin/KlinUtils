using KlinBlazor_App.Web.Common;
using KlinBlazor_App.Web.Data;

using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

public sealed class CustomerEditorViewModel(ICustomerService customers, TimeProvider timeProvider) : ViewModelBase
{
    /// <summary>
    /// Gets the values being edited, or null when the customer does not exist.
    /// </summary>
    public CustomerForm? Form { get; private set; }

    public bool IsLoading { get; private set; } = true;

    public async Task LoadAsync(int? id)
    {
        IsLoading = true;
        Form = null;
        if (id is null)
        {
            Form = new CustomerForm { Since = DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime) };
        }
        else
        {
            Result<Customer, Failure> result = await customers.GetAsync(id.Value);
            Form = result.HasError ? null : CustomerForm.From(result.SuccessValue);
        }

        IsLoading = false;
    }

    /// <summary>
    /// Saves the form.
    /// </summary>
    /// <returns>The saved customer, or null when it failed and the reason is in <see cref="ViewModelBase.Message"/>.</returns>
    public async Task<Customer?> SaveAsync()
    {
        ResetResponse();
        Result<Customer, Failure> result = await customers.SaveAsync(Form!.ToCustomer());
        if (result.HasError)
        {
            UpdateResponse(result.FailureValue);
            return null;
        }

        return result.SuccessValue;
    }
}