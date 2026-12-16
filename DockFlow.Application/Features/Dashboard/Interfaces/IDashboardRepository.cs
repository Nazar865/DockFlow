using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Application.Features.Dashboard.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardSummaryModel> GetSummaryAsync(DateTime nowUtc, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyActivityModel>> GetDailyActivityAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken);
}
