using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Features.Orders.Models;

public sealed class OrderDetailModel
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public string? Purpose { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string HubName { get; set; } = string.Empty;
    public string HubProvince { get; set; } = string.Empty;
    public DateTime ScheduledAtUtc { get; set; }
    public string Destination { get; set; } = string.Empty;
    public OrderUserModel CreatedBy { get; set; } = null!;
    public string? CarrierName { get; set; }
    public string? CarrierPhone { get; set; }
    public string? DriverName { get; set; }
    public string[] ServiceNames { get; set; } = [];
    public string? TrailerType { get; set; }
    public string? TruckNumber { get; set; }
    public string? TrailerNumber { get; set; }
    public string? Dock { get; set; }
    public string? AssignedTo { get; set; }
    public string? WarehouseNote { get; set; }
    public string? NextAction { get; set; }
    public DateTime? NextActionDueAtUtc { get; set; }
    public bool RequiresClientAction { get; set; }
    public int? ConsolidatedTrailers { get; set; }
    public int CommentsCount { get; set; }
    public int PhotosCount { get; set; }
    public List<string> Alerts { get; set; } = [];
    public List<OrderReferenceModel> References { get; set; } = [];
    public List<OrderCargoModel> Cargo { get; set; } = [];
    public List<OrderOperationModel> Operations { get; set; } = [];
    public List<OrderSupplyModel> Supplies { get; set; } = [];
    public List<OrderPaymentModel> Payments { get; set; } = [];
}
