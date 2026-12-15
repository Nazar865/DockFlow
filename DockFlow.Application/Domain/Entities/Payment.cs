namespace DockFlow.Application.Domain.Entities;

public sealed class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public string InvoiceNumber { get; set; } = null!;
    public DateTime PaidAtUtc { get; set; }
}
