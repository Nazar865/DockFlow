using DockFlow.Application.Domain.Enums;
using DockFlow.Application.Features.Dashboard.Interfaces;
using DockFlow.Application.Features.Dashboard.Models;
using DockFlow.Application.Features.Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace DockFlow.Infrastructure.Persistence.Repositories;

public sealed class DashboardRepository(ApplicationDbContext dbContext) : IDashboardRepository
{
    public async Task<DashboardSummaryModel> GetSummaryAsync(DateTime nowUtc, CancellationToken cancellationToken)
    {
        var weekAgo = nowUtc.AddDays(-7);
        var thirtyDaysAgo = nowUtc.AddDays(-30);
        var sixtyDaysAgo = nowUtc.AddDays(-60);

        var orders = dbContext.Orders.AsNoTracking();
        var active = orders.Where(o => o.Status == OrderStatus.New || o.Status == OrderStatus.InProgress);
        var completed = orders.Where(o => o.Status == OrderStatus.Completed);

        var activeOrders = await active.CountAsync(cancellationToken);
        var activeThisWeek = await active.CountAsync(o => o.CreatedAtUtc >= weekAgo, cancellationToken);
        var completed30Days = await completed.CountAsync(
            o => o.ScheduledAtUtc > thirtyDaysAgo && o.ScheduledAtUtc <= nowUtc, cancellationToken);
        var completedPrevious30Days = await completed.CountAsync(
            o => o.ScheduledAtUtc > sixtyDaysAgo && o.ScheduledAtUtc <= thirtyDaysAgo, cancellationToken);

        var awaitingAction = await active.CountAsync(o => o.RequiresClientAction, cancellationToken);
        var alerts = await orders.CountAsync(o => o.Alerts.Any(), cancellationToken);
        var needAttention = await orders.CountAsync(
            o => o.Alerts.Any() ||
                 (o.RequiresClientAction && (o.Status == OrderStatus.New || o.Status == OrderStatus.InProgress)),
            cancellationToken);

        var firstAlert = await orders
            .Where(o => o.Alerts.Any())
            .OrderByDescending(o => o.ScheduledAtUtc)
            .Select(o => new { o.Number, Message = o.Alerts.OrderBy(a => a.Id).Select(a => a.Message).First() })
            .FirstOrDefaultAsync(cancellationToken);

        var spend30Days = await dbContext.Payments
            .Where(p => p.PaidAtUtc > thirtyDaysAgo && p.PaidAtUtc <= nowUtc)
            .SumAsync(p => p.Amount, cancellationToken);

        var balance = await dbContext.Companies
            .OrderBy(c => c.Id)
            .Select(c => c.Balance)
            .FirstOrDefaultAsync(cancellationToken);

        var currentUser = await dbContext.Users
            .Where(u => u.Role == UserRole.Admin)
            .OrderBy(u => u.Id)
            .Select(u => new OrderUserModel(u.Name, u.Initials, u.Role))
            .FirstOrDefaultAsync(cancellationToken);

        return new DashboardSummaryModel(
            currentUser,
            balance,
            activeOrders,
            activeThisWeek,
            completed30Days,
            completedPrevious30Days,
            spend30Days,
            new NeedAttentionModel(needAttention, awaitingAction, alerts, firstAlert?.Number, firstAlert?.Message));
    }

    public async Task<IReadOnlyList<DailyActivityModel>> GetDailyActivityAsync(
        DateTime fromUtc,
        DateTime toUtcExclusive,
        CancellationToken cancellationToken)
    {
        var completed = await dbContext.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Completed && o.ScheduledAtUtc >= fromUtc && o.ScheduledAtUtc < toUtcExclusive)
            .GroupBy(o => o.ScheduledAtUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        var spend = await dbContext.Payments
            .AsNoTracking()
            .Where(p => p.PaidAtUtc >= fromUtc && p.PaidAtUtc < toUtcExclusive)
            .GroupBy(p => p.PaidAtUtc.Date)
            .Select(g => new { Date = g.Key, Total = g.Sum(p => p.Amount) })
            .ToListAsync(cancellationToken);

        var completedByDay = completed.ToDictionary(c => DateOnly.FromDateTime(c.Date), c => c.Count);
        var spendByDay = spend.ToDictionary(s => DateOnly.FromDateTime(s.Date), s => s.Total);

        return completedByDay.Keys
            .Union(spendByDay.Keys)
            .Order()
            .Select(day => new DailyActivityModel(
                day,
                completedByDay.GetValueOrDefault(day),
                spendByDay.GetValueOrDefault(day)))
            .ToList();
    }
}
