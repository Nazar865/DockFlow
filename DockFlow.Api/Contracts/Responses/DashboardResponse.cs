using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Api.Contracts.Responses;

public sealed record DashboardResponse(
    OrderUserResponse? CurrentUser,
    decimal Balance,
    int ActiveOrders,
    int ActiveOrdersThisWeek,
    int Completed30Days,
    decimal? CompletedChangePercent,
    decimal Spend30Days,
    decimal AverageSpendPerOrder,
    NeedAttentionResponse NeedAttention,
    DashboardPeriod Period,
    IReadOnlyList<ActivityPointResponse> Activity,
    string? BestPeriodLabel,
    decimal BestPeriodSpend);
