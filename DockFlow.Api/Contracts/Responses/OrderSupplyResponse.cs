namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderSupplyResponse(string Sku, string Category, int Quantity, decimal UnitPrice, decimal Total);
