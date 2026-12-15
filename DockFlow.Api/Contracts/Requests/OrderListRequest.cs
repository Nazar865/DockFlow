using DockFlow.Application.Domain.Enums;
using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Api.Contracts.Requests;

public sealed class OrderListRequest
{
    public string? Search { get; init; }
    public int? HubId { get; init; }
    public OrderStatus? Status { get; init; }
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }
    public OrderTab Tab { get; init; } = OrderTab.All;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 6;
}
