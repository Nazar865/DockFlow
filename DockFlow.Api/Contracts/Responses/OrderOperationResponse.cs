namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderOperationResponse(
    string Name,
    bool IsBillable,
    string? TrailerNumber,
    int Quantity,
    string? UnitTypeName,
    DateTime AppliedAtUtc,
    int CommentsCount,
    int PhotosCount,
    string? UnitDimensions);
