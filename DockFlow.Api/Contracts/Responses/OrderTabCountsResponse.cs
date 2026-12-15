namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderTabCountsResponse(int All, int CrossDock, int Consolidation, int Alerts, int Drafts);
