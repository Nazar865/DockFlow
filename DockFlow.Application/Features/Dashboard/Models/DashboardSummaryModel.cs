using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Application.Features.Dashboard.Models;

public sealed record DashboardSummaryModel(
    OrderUserModel? CurrentUser,
    decimal Balance,
    int ActiveOrders,
    int ActiveOrdersThisWeek,
    int Completed30Days,
    int CompletedPrevious30Days,
    decimal Spend30Days,
    NeedAttentionModel NeedAttention);
