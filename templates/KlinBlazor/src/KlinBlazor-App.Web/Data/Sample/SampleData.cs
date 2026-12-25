using KlinBlazor_App.Web.Common;

namespace KlinBlazor_App.Web.Data.Sample;

/// <summary>
/// Made-up records, so every page has something to show. The same data is produced on every start.
/// </summary>
internal static class SampleData
{
    private static readonly string[] CustomerNames =
    [
        "Harmattan Foods", "Lekki Print Works", "Zuma Rock Hotels", "Calabar Marine", "Jos Plateau Farms", "Oshun Textiles",
        "Savannah Logistics", "Benin Bronze Studio", "Kano Leather House", "Delta Fresh Fish", "Enugu Coal Cafe", "Badagry Books",
        "Ilorin Pottery", "Yola Solar", "Abeokuta Dyes", "Owerri Pharmacy", "Minna Hardware", "Uyo Furniture",
    ];

    private static readonly string[] Cities = ["Lagos", "Abuja", "Kano", "Ibadan", "Port Harcourt", "Enugu"];

    private static readonly string[] Interests = ["Hardware", "Software", "Training", "Support"];

    private static readonly int[] MonthlyOrders = [6, 7, 5, 8, 9, 7, 10, 9, 11, 10, 12, 13];

    public static IReadOnlyList<Product> Products { get; } =
    [
        new("POS", "Point-of-sale terminal", 145_000m),
        new("PRN", "Receipt printer", 62_500m),
        new("SCN", "Barcode scanner", 38_000m),
        new("LIC", "Annual licence", 180_000m),
        new("TRN", "Training day", 95_000m),
        new("SUP", "Support pack", 48_000m),
    ];

    public static List<Customer> Customers(DateOnly today)
    {
        return
        [
            .. CustomerNames.Select((name, index) => new Customer
            {
                Id = index + 1,
                Name = name,
                Email = $"accounts@{Slug(name)}.example.com",
                Phone = $"0800 000 {index + 1:D4}",
                City = Cities[index % Cities.Length],
                Status = (index % 5) switch { 3 => CustomerStatus.Prospect, 4 => CustomerStatus.Dormant, _ => CustomerStatus.Active },
                Since = today.AddDays(-40 - (index * 53)),
                CreditLimit = 250_000m * ((index % 4) + 1),
                Satisfaction = 3 + (index % 3),
                Interests = [Interests[index % 4], Interests[(index + 1) % 4]],
            }),
        ];
    }

    public static List<Order> Orders(DateOnly today)
    {
        List<Order> orders = [];
        DateOnly firstMonth = new DateOnly(today.Year, today.Month, 1).AddMonths(-(MonthlyOrders.Length - 1));

        for (int month = 0; month < MonthlyOrders.Length; month++)
        {
            for (int position = 0; position < MonthlyOrders[month]; position++)
            {
                DateOnly date = firstMonth.AddMonths(month).AddDays((position * 27) / MonthlyOrders[month]);
                if (date <= today)
                {
                    orders.Add(CreateOrder(orders.Count + 1, date, today));
                }
            }
        }

        return orders;
    }

    public static List<TeamMember> Team()
    {
        return
        [
            new() { Id = 1, Name = "Demo Administrator", Email = "admin@example.com", Role = Roles.Administrator },
            new() { Id = 2, Name = "Demo Member", Email = "member@example.com", Role = Roles.Member },
            new() { Id = 3, Name = "Bola Adeyemi", Email = "bola@example.com", Role = Roles.Member },
            new() { Id = 4, Name = "Chidi Okafor", Email = "chidi@example.com", Role = Roles.Member },
            new() { Id = 5, Name = "Halima Sani", Email = "halima@example.com", Role = Roles.Administrator, IsActive = false },
        ];
    }

    private static Order CreateOrder(int id, DateOnly date, DateOnly today)
    {
        int customer = (id * 7) % CustomerNames.Length;
        int age = today.DayNumber - date.DayNumber;
        return new Order
        {
            Id = id,
            CustomerId = customer + 1,
            CustomerName = CustomerNames[customer],
            Date = date,
            DeliveryDate = date.AddDays(7),
            Status = id % 11 == 0 ? OrderStatus.Cancelled : age < 6 ? OrderStatus.Pending : age < 14 ? OrderStatus.Shipped : OrderStatus.Delivered,
            Lines =
            [
                new(Products[id % 6].Name, 1 + (id % 3), Products[id % 6].Price),
                new(Products[(id + 2) % 6].Name, 1 + (id % 2), Products[(id + 2) % 6].Price),
            ],
        };
    }

    private static string Slug(string name)
    {
        return string.Concat(name.Where(char.IsLetter).Select(char.ToLowerInvariant));
    }
}