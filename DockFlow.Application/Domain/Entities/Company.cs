namespace DockFlow.Application.Domain.Entities;

public sealed class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Balance { get; set; }
}
