using DockFlow.Application.Features.Dashboard.Models;
using DockFlow.Application.Features.Dashboard.Services;
using DockFlow.Tests.Fakes;
using Xunit;

namespace DockFlow.Tests;

public class DashboardServiceTests
{
    private static readonly NeedAttentionModel NoAttention = new(0, 0, 0, null, null);

    private static DashboardSummaryModel Summary(int completed = 10, int previous = 8, decimal spend = 100m) =>
        new(null, 0m, 5, 2, completed, previous, spend, NoAttention);

    private static DashboardService Service(DashboardSummaryModel summary, params DailyActivityModel[] daily) =>
        new(new FakeDashboardRepository(summary, daily));

    [Theory]
    [InlineData(DashboardPeriod.Day, 14)]
    [InlineData(DashboardPeriod.Cw, 10)]
    [InlineData(DashboardPeriod.Month, 6)]
    [InlineData(DashboardPeriod.Quarter, 4)]
    public async Task GetAsync_ReturnsExpectedNumberOfPoints(DashboardPeriod period, int expected)
    {
        var result = await Service(Summary()).GetAsync(period, CancellationToken.None);

        Assert.Equal(expected, result.Activity.Count);
    }

    [Fact]
    public async Task GetAsync_SumsDailyActivityIntoBuckets()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var service = Service(Summary(), new DailyActivityModel(today, 2, 10m), new DailyActivityModel(today, 1, 5m));

        var result = await service.GetAsync(DashboardPeriod.Day, CancellationToken.None);

        var last = result.Activity[^1];
        Assert.Equal(3, last.Completed);
        Assert.Equal(15m, last.Spend);
    }

    [Fact]
    public async Task GetAsync_ReturnsBestPeriodBySpend()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var service = Service(
            Summary(),
            new DailyActivityModel(today.AddDays(-3), 1, 20m),
            new DailyActivityModel(today, 1, 80m));

        var result = await service.GetAsync(DashboardPeriod.Day, CancellationToken.None);

        Assert.Equal(80m, result.BestPeriodSpend);
        Assert.Equal(result.Activity[^1].Label, result.BestPeriodLabel);
    }

    [Fact]
    public async Task GetAsync_HasNoBestPeriod_WhenNothingWasSpent()
    {
        var result = await Service(Summary()).GetAsync(DashboardPeriod.Month, CancellationToken.None);

        Assert.Null(result.BestPeriodLabel);
    }

    [Theory]
    [InlineData(12, 10, 20.0)]
    [InlineData(8, 10, -20.0)]
    [InlineData(10, 10, 0.0)]
    public async Task GetAsync_CalculatesCompletedChangePercent(int current, int previous, double expected)
    {
        var result = await Service(Summary(current, previous)).GetAsync(DashboardPeriod.Month, CancellationToken.None);

        Assert.Equal((decimal)expected, result.CompletedChangePercent);
    }

    [Fact]
    public async Task GetAsync_ChangePercentIsNull_WhenPreviousPeriodIsEmpty()
    {
        var result = await Service(Summary(5, 0)).GetAsync(DashboardPeriod.Month, CancellationToken.None);

        Assert.Null(result.CompletedChangePercent);
    }

    [Fact]
    public async Task GetAsync_CalculatesAverageSpendPerOrder()
    {
        var result = await Service(Summary(4, 1, 100m)).GetAsync(DashboardPeriod.Month, CancellationToken.None);

        Assert.Equal(25m, result.AverageSpendPerOrder);
    }

    [Fact]
    public async Task GetAsync_AverageSpendIsZero_WhenNoCompletedOrders()
    {
        var result = await Service(Summary(0, 0, 0m)).GetAsync(DashboardPeriod.Month, CancellationToken.None);

        Assert.Equal(0m, result.AverageSpendPerOrder);
    }
}
