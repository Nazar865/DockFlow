using DockFlow.Application.Common.Exceptions;
using DockFlow.Application.Common.Models;
using DockFlow.Application.Features.Orders.Interfaces;
using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Application.Features.Orders.Services;

public sealed class OrderService(IOrderRepository orderRepository) : IOrderService
{
    private const int MaxPage = 100_000;
    private const int MaxPageSize = 50;

    public Task<PagedResult<OrderListItemModel>> GetListAsync(OrderListFilterModel filter, CancellationToken cancellationToken) =>
        orderRepository.GetListAsync(Normalize(filter), cancellationToken);

    public Task<IReadOnlyList<OrderListItemModel>> GetRecentAsync(int count, CancellationToken cancellationToken) =>
        orderRepository.GetRecentAsync(Math.Clamp(count, 1, MaxPageSize), cancellationToken);

    public Task<OrderTabCountsModel> GetTabCountsAsync(OrderListFilterModel filter, CancellationToken cancellationToken) =>
        orderRepository.GetTabCountsAsync(Normalize(filter), cancellationToken);

    public async Task<OrderDetailModel> GetDetailAsync(int id, CancellationToken cancellationToken) =>
        await orderRepository.GetDetailAsync(id, cancellationToken)
        ?? throw new NotFoundException("Order", id);

    private static OrderListFilterModel Normalize(OrderListFilterModel filter) =>
        filter with
        {
            Search = string.IsNullOrWhiteSpace(filter.Search) ? null : filter.Search.Trim(),
            Page = Math.Clamp(filter.Page, 1, MaxPage),
            PageSize = Math.Clamp(filter.PageSize, 1, MaxPageSize)
        };
}
