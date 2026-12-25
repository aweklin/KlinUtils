namespace KlinBlazor_App.Web.Data;

public sealed record OrderLine(string Product, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}