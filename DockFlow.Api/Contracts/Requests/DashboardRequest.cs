using DockFlow.Application.Features.Dashboard.Models;

namespace DockFlow.Api.Contracts.Requests;

public sealed class DashboardRequest
{
    public DashboardPeriod Period { get; init; } = DashboardPeriod.Month;
}
