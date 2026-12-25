using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data;

public interface ICustomerService
{
    Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<Customer, Failure>> GetAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds the customer when its id is 0, and otherwise replaces the one with that id.
    /// </summary>
    /// <param name="customer">The customer to save.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The saved customer, or why it could not be saved.</returns>
    Task<Result<Customer, Failure>> SaveAsync(Customer customer, CancellationToken cancellationToken = default);

    Task<Result<Customer, Failure>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}