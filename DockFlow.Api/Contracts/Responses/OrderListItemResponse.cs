using DockFlow.Application.Domain.Enums;

namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderListItemResponse(
    int Id,
    string Number,
    OrderType Type,
    OrderStatus Status,
    string? Purpose,
    string HubName,
    DateTime ScheduledAtUtc,
    string Destination,
    string? CarrierName,
    string? DriverName,
    int? ConsolidatedTrailers,
    OrderUserResponse CreatedBy,
    IReadOnlyList<OrderReferenceResponse> References,
    IReadOnlyList<OrderCargoResponse> Cargo,
    string? NextAction,
    DateTime? NextActionDueAtUtc,
    bool RequiresClientAction,
    string? AlertMessage,
    int CommentsCount,
    int PhotosCount,
    decimal? LastPaymentAmount,
    string? LastInvoiceNumber);
