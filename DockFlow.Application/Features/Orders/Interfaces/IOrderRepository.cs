using DockFlow.Application.Common.Models;
using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Application.Features.Orders.Interfaces;

public interface IOrderRepository
{
    Task<PagedResult<OrderListItemModel>> GetListAsync(OrderListFilterModel filter, CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderListItemModel>> GetRecentAsync(int count, CancellationToken cancellationToken);

    Task<OrderTabCountsModel> GetTabCountsAsync(OrderListFilterModel filter, CancellationToken cancellationToken);

    Task<OrderDetailModel?> GetDetailAsync(int id, CancellationToken cancellationToken);
}
