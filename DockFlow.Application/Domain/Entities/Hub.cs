namespace DockFlow.Application.Domain.Entities;

public sealed class Hub
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Province { get; set; } = null!;
}
