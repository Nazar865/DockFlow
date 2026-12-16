namespace DockFlow.Api.Contracts.Responses;

public sealed record NeedAttentionResponse(
    int Total,
    int AwaitingAction,
    int Alerts,
    string? FirstAlertOrderNumber,
    string? FirstAlertMessage);
