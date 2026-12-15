namespace DockFlow.Application.Domain.Entities;

public sealed class Carrier
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Phone { get; set; }
}
