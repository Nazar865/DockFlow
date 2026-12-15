namespace DockFlow.Application.Domain.Entities;

public sealed class UnitType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Dimensions { get; set; }
}
