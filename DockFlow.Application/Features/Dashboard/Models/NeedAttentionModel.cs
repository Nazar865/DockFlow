namespace DockFlow.Application.Features.Dashboard.Models;

public sealed record NeedAttentionModel(
    int Total,
    int AwaitingAction,
    int Alerts,
    string? FirstAlertOrderNumber,
    string? FirstAlertMessage);
