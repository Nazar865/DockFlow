namespace DockFlow.Application.Domain.Entities;

public sealed class OrderAlert
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Message { get; set; } = null!;
}
