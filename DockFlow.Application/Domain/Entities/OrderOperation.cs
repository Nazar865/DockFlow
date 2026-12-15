namespace DockFlow.Application.Domain.Entities;

public sealed class OrderOperation
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Name { get; set; } = null!;
    public bool IsBillable { get; set; }
    public string? TrailerNumber { get; set; }
    public int Quantity { get; set; }
    public int? UnitTypeId { get; set; }
    public UnitType? UnitType { get; set; }
    public DateTime AppliedAtUtc { get; set; }
    public int CommentsCount { get; set; }
    public int PhotosCount { get; set; }
}
