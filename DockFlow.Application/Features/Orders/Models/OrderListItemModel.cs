using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Features.Orders.Models;

public sealed class OrderListItemModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public string? Purpose { get; set; }
    public string HubName { get; set; } = string.Empty;
    public DateTime ScheduledAtUtc { get; set; }
    public string Destination { get; set; } = string.Empty;
    public string? CarrierName { get; set; }
    public string? DriverName { get; set; }
    public int? ConsolidatedTrailers { get; set; }
    public OrderUserModel CreatedBy { get; set; } = null!;
    public List<OrderReferenceModel> References { get; set; } = [];
    public List<OrderCargoModel> Cargo { get; set; } = [];
    public string? NextAction { get; set; }
    public DateTime? NextActionDueAtUtc { get; set; }
    public bool RequiresClientAction { get; set; }
    public string? AlertMessage { get; set; }
    public int CommentsCount { get; set; }
    public int PhotosCount { get; set; }
    public decimal? LastPaymentAmount { get; set; }
    public string? LastInvoiceNumber { get; set; }
}
