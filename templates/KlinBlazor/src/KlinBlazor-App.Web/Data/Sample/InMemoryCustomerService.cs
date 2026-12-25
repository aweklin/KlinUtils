using KlinUtils.Common.Monads.Results;

namespace KlinBlazor_App.Web.Data.Sample;

internal sealed class InMemoryCustomerService : ICustomerService
{
    private readonly Lock _lock = new();
    private readonly List<Customer> _customers;
    private int _lastId;

    public InMemoryCustomerService(TimeProvider timeProvider)
    {
        _customers = SampleData.Customers(DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime));
        _lastId = _customers.Count;
    }

    public Task<IReadOnlyList<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<Customer>>([.. _customers.OrderBy(customer => customer.Name)]);
        }
    }

    public Task<Result<Customer, Failure>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            Customer? customer = _customers.Find(candidate => candidate.Id == id);
            return Task.FromResult(customer is null ? NotFound(id) : customer);
        }
    }

    public Task<Result<Customer, Failure>> SaveAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (_customers.Exists(other => other.Id != customer.Id && string.Equals(other.Email, customer.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Task.FromResult<Result<Customer, Failure>>(new ConflictError("Another customer already uses this email address."));
            }

            if (customer.Id == 0)
            {
                Customer added = customer with { Id = ++_lastId };
                _customers.Add(added);
                return Task.FromResult<Result<Customer, Failure>>(added);
            }

            int index = _customers.FindIndex(candidate => candidate.Id == customer.Id);
            if (index < 0)
            {
                return Task.FromResult(NotFound(customer.Id));
            }

            _customers[index] = customer;
            return Task.FromResult<Result<Customer, Failure>>(customer);
        }
    }

    public Task<Result<Customer, Failure>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            Customer? customer = _customers.Find(candidate => candidate.Id == id);
            if (customer is null)
            {
                return Task.FromResult(NotFound(id));
            }

            _customers.Remove(customer);
            return Task.FromResult<Result<Customer, Failure>>(customer);
        }
    }

    private static Result<Customer, Failure> NotFound(int id)
    {
        return new NotFoundError($"Customer {id} does not exist.");
    }
}