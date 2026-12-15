namespace DockFlow.Application.Domain.Entities;

public sealed class OrderReference
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string ReferenceNumber { get; set; } = null!;
    public string? SubNumber { get; set; }
    public int? Pallets { get; set; }
}
