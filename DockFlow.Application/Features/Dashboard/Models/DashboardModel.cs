using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Application.Features.Dashboard.Models;

public sealed record DashboardModel(
    OrderUserModel? CurrentUser,
    decimal Balance,
    int ActiveOrders,
    int ActiveOrdersThisWeek,
    int Completed30Days,
    decimal? CompletedChangePercent,
    decimal Spend30Days,
    decimal AverageSpendPerOrder,
    NeedAttentionModel NeedAttention,
    DashboardPeriod Period,
    IReadOnlyList<ActivityPointModel> Activity,
    string? BestPeriodLabel,
    decimal BestPeriodSpend);
