namespace DockFlow.Application.Features.Orders.Models;

public sealed record OrderPaymentModel(decimal Amount, string InvoiceNumber, DateTime PaidAtUtc);
