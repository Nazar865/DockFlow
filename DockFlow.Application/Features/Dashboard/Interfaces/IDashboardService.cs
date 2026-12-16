using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Application.Features.Dashboard.Interfaces;

public interface IDashboardService
{
    Task<DashboardModel> GetAsync(DashboardPeriod period, CancellationToken cancellationToken);
}
