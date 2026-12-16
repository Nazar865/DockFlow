using DockFlow.Api.Contracts.Requests;
using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Common.Models;
using DockFlow.Application.Features.Orders.Models;

namespace DockFlow.Api.Contracts.Mappings;

public static class OrderContractMappings
{
    public static OrderListFilterModel ToModel(this OrderListRequest request) =>
        new(request.Search, request.HubId, request.Status, request.DateFrom, request.DateTo, request.Tab, request.Page, request.PageSize);

    public static PagedResponse<OrderListItemResponse> ToResponse(this PagedResult<OrderListItemModel> result) =>
        new(result.Items.Select(ToResponse).ToList(), result.Total, result.Page, result.PageSize, result.TotalPages);

    public static OrderTabCountsResponse ToResponse(this OrderTabCountsModel model) =>
        new(model.All, model.CrossDock, model.Consolidation, model.Alerts, model.Drafts);

    public static OrderDetailResponse ToResponse(this OrderDetailModel model) =>
        new(
            model.Id,
            model.Number,
            model.Type,
            model.Status,
            model.Purpose,
            model.CompanyName,
            model.HubName,
            model.HubProvince,
            model.ScheduledAtUtc,
            model.Destination,
            new OrderUserResponse(model.CreatedBy.Name, model.CreatedBy.Initials, model.CreatedBy.Role),
            model.CarrierName,
            model.CarrierPhone,
            model.DriverName,
            model.ServiceNames,
            model.TrailerType,
            model.TruckNumber,
            model.TrailerNumber,
            model.Dock,
            model.AssignedTo,
            model.WarehouseNote,
            model.NextAction,
            model.NextActionDueAtUtc,
            model.RequiresClientAction,
            model.ConsolidatedTrailers,
            model.CommentsCount,
            model.PhotosCount,
            model.Alerts,
            model.References.Select(r => new OrderReferenceResponse(r.ReferenceNumber, r.SubNumber, r.Pallets)).ToList(),
            model.Cargo.Select(c => new OrderCargoResponse(c.UnitTypeName, c.DeclaredQuantity, c.ActualQuantity, c.UnitDimensions)).ToList(),
            model.Operations.Select(o => new OrderOperationResponse(
                o.Name, o.IsBillable, o.TrailerNumber, o.Quantity, o.UnitTypeName, o.AppliedAtUtc, o.CommentsCount, o.PhotosCount, o.UnitDimensions)).ToList(),
            model.Supplies.Select(s => new OrderSupplyResponse(s.Sku, s.Category, s.Quantity, s.UnitPrice, s.Total)).ToList(),
            model.Supplies.Sum(s => s.Total),
            model.Payments.Select(p => new OrderPaymentResponse(p.Amount, p.InvoiceNumber, p.PaidAtUtc)).ToList());

    public static OrderListItemResponse ToResponse(this OrderListItemModel model) =>
        new(
            model.Id,
            model.Number,
            model.Type,
            model.Status,
            model.Purpose,
            model.HubName,
            model.ScheduledAtUtc,
            model.Destination,
            model.CarrierName,
            model.DriverName,
            model.ConsolidatedTrailers,
            new OrderUserResponse(model.CreatedBy.Name, model.CreatedBy.Initials, model.CreatedBy.Role),
            model.References.Select(r => new OrderReferenceResponse(r.ReferenceNumber, r.SubNumber, r.Pallets)).ToList(),
            model.Cargo.Select(c => new OrderCargoResponse(c.UnitTypeName, c.DeclaredQuantity, c.ActualQuantity, c.UnitDimensions)).ToList(),
            model.NextAction,
            model.NextActionDueAtUtc,
            model.RequiresClientAction,
            model.AlertMessage,
            model.CommentsCount,
            model.PhotosCount,
            model.LastPaymentAmount,
            model.LastInvoiceNumber);
}
