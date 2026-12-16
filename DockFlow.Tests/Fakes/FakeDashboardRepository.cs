using DockFlow.Application.Features.Dashboard.Interfaces;
using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Tests.Fakes;

public sealed class FakeDashboardRepository(
    DashboardSummaryModel summary,
    IReadOnlyList<DailyActivityModel> daily) : IDashboardRepository
{
    public Task<DashboardSummaryModel> GetSummaryAsync(DateTime nowUtc, CancellationToken cancellationToken) =>
        Task.FromResult(summary);

    public Task<IReadOnlyList<DailyActivityModel>> GetDailyActivityAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken) =>
        Task.FromResult(daily);
}
