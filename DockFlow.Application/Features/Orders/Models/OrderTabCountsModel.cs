namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderTabCountsModel(int All, int CrossDock, int Consolidation, int Alerts, int Drafts);
