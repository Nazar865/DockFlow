namespace DockFlow.Application.Domain.Entities;

public sealed class OrderCargoLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int UnitTypeId { get; set; }
    public UnitType UnitType { get; set; } = null!;
    public int DeclaredQuantity { get; set; }
    public int? ActualQuantity { get; set; }
}
