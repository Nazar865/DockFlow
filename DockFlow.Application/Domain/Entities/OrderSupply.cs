namespace DockFlow.Application.Domain.Entities;

public sealed class OrderSupply
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int SupplyId { get; set; }
    public Supply Supply { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
