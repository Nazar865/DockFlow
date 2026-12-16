using DockFlow.Application.Common.Models;
using DockFlow.Application.Features.Orders.Interfaces;
using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Tests.Fakes;

public sealed class FakeOrderRepository : IOrderRepository
{
    public OrderListFilterModel? ReceivedFilter { get; private set; }

    public OrderDetailModel? Detail { get; set; }

    public int? ReceivedRecentCount { get; private set; }

    public Task<PagedResult<OrderListItemModel>> GetListAsync(OrderListFilterModel filter, CancellationToken cancellationToken)
    {
        ReceivedFilter = filter;
        return Task.FromResult(new PagedResult<OrderListItemModel>([], 0, filter.Page, filter.PageSize));
    }

    public Task<IReadOnlyList<OrderListItemModel>> GetRecentAsync(int count, CancellationToken cancellationToken)
    {
        ReceivedRecentCount = count;
        return Task.FromResult<IReadOnlyList<OrderListItemModel>>([]);
    }

    public Task<OrderTabCountsModel> GetTabCountsAsync(OrderListFilterModel filter, CancellationToken cancellationToken)
    {
        ReceivedFilter = filter;
        return Task.FromResult(new OrderTabCountsModel(0, 0, 0, 0, 0));
    }

    public Task<OrderDetailModel?> GetDetailAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(Detail);
}
