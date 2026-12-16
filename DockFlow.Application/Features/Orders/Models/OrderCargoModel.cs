namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderCargoModel(string UnitTypeName, int DeclaredQuantity, int? ActualQuantity, string? UnitDimensions);
