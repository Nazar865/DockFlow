using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Domain.Entities;

public sealed class Order
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public string? Purpose { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ScheduledAtUtc { get; set; }
    public string Destination { get; set; } = null!;

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;
    public int HubId { get; set; }
    public Hub Hub { get; set; } = null!;
    public int CreatedById { get; set; }
    public AppUser CreatedBy { get; set; } = null!;
    public int? CarrierId { get; set; }
    public Carrier? Carrier { get; set; }
    public string? DriverName { get; set; }

    public string? NextAction { get; set; }
    public DateTime? NextActionDueAtUtc { get; set; }
    public bool RequiresClientAction { get; set; }
    public int? ConsolidatedTrailers { get; set; }

    public string[] ServiceNames { get; set; } = [];
    public string? TrailerType { get; set; }
    public string? TruckNumber { get; set; }
    public string? TrailerNumber { get; set; }
    public string? Dock { get; set; }
    public string? AssignedTo { get; set; }
    public string? WarehouseNote { get; set; }
    public int CommentsCount { get; set; }
    public int PhotosCount { get; set; }

    public List<OrderReference> References { get; set; } = [];
    public List<OrderCargoLine> CargoLines { get; set; } = [];
    public List<OrderOperation> Operations { get; set; } = [];
    public List<OrderSupply> Supplies { get; set; } = [];
    public List<OrderAlert> Alerts { get; set; } = [];
    public List<Payment> Payments { get; set; } = [];
}
