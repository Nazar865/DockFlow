namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderReferenceModel(string ReferenceNumber, string? SubNumber, int? Pallets);
