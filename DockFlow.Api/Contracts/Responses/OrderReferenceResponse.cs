namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderReferenceResponse(string ReferenceNumber, string? SubNumber, int? Pallets);
