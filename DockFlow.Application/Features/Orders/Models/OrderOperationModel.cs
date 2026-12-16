namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderOperationModel(
    string Name,
    bool IsBillable,
    string? TrailerNumber,
    int Quantity,
    string? UnitTypeName,
    DateTime AppliedAtUtc,
    int CommentsCount,
    int PhotosCount,
    string? UnitDimensions);
