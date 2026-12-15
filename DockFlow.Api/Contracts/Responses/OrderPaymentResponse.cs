namespace DockFlow.Api.Contracts.Responses;

public sealed record OrderPaymentResponse(decimal Amount, string InvoiceNumber, DateTime PaidAtUtc);
