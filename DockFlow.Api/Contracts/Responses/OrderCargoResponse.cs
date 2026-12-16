namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderCargoResponse(string UnitTypeName, int DeclaredQuantity, int? ActualQuantity, string? UnitDimensions);
