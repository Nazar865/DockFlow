using DockFlow.Application.Domain.Enums;

namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderListFilterModel(
    string? Search,
    int? HubId,
    OrderStatus? Status,
    DateOnly? DateFrom,
    DateOnly? DateTo,
    OrderTab Tab,
    int Page,
    int PageSize);
