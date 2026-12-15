namespace DockFlow.Application.Domain.Entities;

public sealed class Supply
{
    public int Id { get; set; }
    public string Sku { get; set; } = null!;
    public string Category { get; set; } = null!;
}
