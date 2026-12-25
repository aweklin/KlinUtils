using System.ComponentModel.DataAnnotations;

using KlinBlazor_App.Web.Data;

namespace KlinBlazor_App.Web.Components.Pages.Customers;

/// <summary>
/// What the customer form edits. It is separate from <see cref="Customer"/>, so half-finished edits never reach the data.
/// </summary>
public sealed class CustomerForm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter the customer's name.")]
    [StringLength(100, ErrorMessage = "Keep the name under {1} characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter an email address.")]
    [EmailAddress(ErrorMessage = "Enter a full email address, such as name@example.com.")]
    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a city from the list.")]
    public string? City { get; set; }

    public CustomerStatus Status { get; set; } = CustomerStatus.Prospect;

    public DateOnly Since { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "Enter a credit limit between {1} and {2}.")]
    public decimal CreditLimit { get; set; }

    public int Satisfaction { get; set; }

    public IReadOnlyList<string> Interests { get; set; } = [];

    [StringLength(500, ErrorMessage = "Keep the notes under {1} characters.")]
    public string Notes { get; set; } = string.Empty;

    public static CustomerForm From(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return new CustomerForm
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            City = customer.City,
            Status = customer.Status,
            Since = customer.Since,
            CreditLimit = customer.CreditLimit,
            Satisfaction = customer.Satisfaction,
            Interests = customer.Interests,
            Notes = customer.Notes,
        };
    }

    public Customer ToCustomer()
    {
        return new Customer
        {
            Id = Id,
            Name = Name.Trim(),
            Email = Email.Trim(),
            Phone = Phone.Trim(),
            City = City ?? string.Empty,
            Status = Status,
            Since = Since,
            CreditLimit = CreditLimit,
            Satisfaction = Satisfaction,
            Interests = Interests,
            Notes = Notes.Trim(),
        };
    }
}