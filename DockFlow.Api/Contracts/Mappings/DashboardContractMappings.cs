using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Api.Contracts.Mappings;

public static class DashboardContractMappings
{
    public static DashboardResponse ToResponse(this DashboardModel model) =>
        new(
            model.CurrentUser is null
                ? null
                : new OrderUserResponse(model.CurrentUser.Name, model.CurrentUser.Initials, model.CurrentUser.Role),
            model.Balance,
            model.ActiveOrders,
            model.ActiveOrdersThisWeek,
            model.Completed30Days,
            model.CompletedChangePercent,
            model.Spend30Days,
            model.AverageSpendPerOrder,
            new NeedAttentionResponse(
                model.NeedAttention.Total,
                model.NeedAttention.AwaitingAction,
                model.NeedAttention.Alerts,
                model.NeedAttention.FirstAlertOrderNumber,
                model.NeedAttention.FirstAlertMessage),
            model.Period,
            model.Activity.Select(a => new ActivityPointResponse(a.Label, a.Completed, a.Spend)).ToList(),
            model.BestPeriodLabel,
            model.BestPeriodSpend);
}
