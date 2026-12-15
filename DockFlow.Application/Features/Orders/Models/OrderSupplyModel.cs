namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderSupplyModel(string Sku, string Category, int Quantity, decimal UnitPrice)
{
    public decimal Total => Quantity * UnitPrice;
}
