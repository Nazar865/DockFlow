using System.Globalization;
using DockFlow.Application.Features.Dashboard.Interfaces;
using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Application.Features.Dashboard.Services;

public sealed class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
{
    public async Task<DashboardModel> GetAsync(DashboardPeriod period, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        var buckets = BuildBuckets(today, period);
        var from = buckets[0].ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = NextBucket(buckets[^1], period).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var summary = await dashboardRepository.GetSummaryAsync(now, cancellationToken);
        var daily = await dashboardRepository.GetDailyActivityAsync(from, to, cancellationToken);

        var activity = buckets
            .Select(bucket => new ActivityPointModel(
                FormatLabel(bucket, period),
                daily.Where(d => BucketStart(d.Date, period) == bucket).Sum(d => d.Completed),
                daily.Where(d => BucketStart(d.Date, period) == bucket).Sum(d => d.Spend)))
            .ToList();

        var best = activity.MaxBy(a => a.Spend);
        var average = summary.Completed30Days == 0 ? 0 : Math.Round(summary.Spend30Days / summary.Completed30Days, 2);

        return new DashboardModel(
            summary.CurrentUser,
            summary.Balance,
            summary.ActiveOrders,
            summary.ActiveOrdersThisWeek,
            summary.Completed30Days,
            CalculateChangePercent(summary.Completed30Days, summary.CompletedPrevious30Days),
            summary.Spend30Days,
            average,
            summary.NeedAttention,
            period,
            activity,
            best is { Spend: > 0 } ? best.Label : null,
            best?.Spend ?? 0);
    }

    private static decimal? CalculateChangePercent(int current, int previous) =>
        previous == 0 ? null : Math.Round((current - previous) * 100m / previous, 1);

    private static List<DateOnly> BuildBuckets(DateOnly today, DashboardPeriod period)
    {
        var count = period switch
        {
            DashboardPeriod.Day => 14,
            DashboardPeriod.Cw => 10,
            DashboardPeriod.Month => 6,
            _ => 4
        };

        var buckets = new List<DateOnly> { BucketStart(today, period) };
        for (var i = 1; i < count; i++)
        {
            buckets.Insert(0, PreviousBucket(buckets[0], period));
        }

        return buckets;
    }

    private static DateOnly BucketStart(DateOnly date, DashboardPeriod period) => period switch
    {
        DashboardPeriod.Day => date,
        DashboardPeriod.Cw => date.AddDays(-(((int)date.DayOfWeek + 6) % 7)),
        DashboardPeriod.Month => new DateOnly(date.Year, date.Month, 1),
        _ => new DateOnly(date.Year, (date.Month - 1) / 3 * 3 + 1, 1)
    };

    private static DateOnly NextBucket(DateOnly start, DashboardPeriod period) => period switch
    {
        DashboardPeriod.Day => start.AddDays(1),
        DashboardPeriod.Cw => start.AddDays(7),
        DashboardPeriod.Month => start.AddMonths(1),
        _ => start.AddMonths(3)
    };

    private static DateOnly PreviousBucket(DateOnly start, DashboardPeriod period) => period switch
    {
        DashboardPeriod.Day => start.AddDays(-1),
        DashboardPeriod.Cw => start.AddDays(-7),
        DashboardPeriod.Month => start.AddMonths(-1),
        _ => start.AddMonths(-3)
    };

    private static string FormatLabel(DateOnly start, DashboardPeriod period) => period switch
    {
        DashboardPeriod.Day => start.ToString("d MMM", CultureInfo.InvariantCulture),
        DashboardPeriod.Cw => $"CW{ISOWeek.GetWeekOfYear(start.ToDateTime(TimeOnly.MinValue))}",
        DashboardPeriod.Month => start.ToString("MMM yyyy", CultureInfo.InvariantCulture),
        _ => $"Q{(start.Month - 1) / 3 + 1} {start.Year}"
    };
}
