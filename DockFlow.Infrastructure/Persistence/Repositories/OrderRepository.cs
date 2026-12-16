using System.Linq.Expressions;
using DockFlow.Application.Common.Models;
using DockFlow.Application.Domain.Entities;
using DockFlow.Application.Domain.Enums;
using DockFlow.Application.Features.Orders.Interfaces;
using DockFlow.Application.Features.Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace DockFlow.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(ApplicationDbContext dbContext) : IOrderRepository
{
    private static readonly Expression<Func<Order, OrderListItemModel>> ListItemProjection = o =>
        new OrderListItemModel
        {
            Id = o.Id,
            Number = o.Number,
            Type = o.Type,
            Status = o.Status,
            Purpose = o.Purpose,
            HubName = o.Hub.Name,
            ScheduledAtUtc = o.ScheduledAtUtc,
            Destination = o.Destination,
            CarrierName = o.Carrier != null ? o.Carrier.Name : null,
            DriverName = o.DriverName,
            ConsolidatedTrailers = o.ConsolidatedTrailers,
            CreatedBy = new OrderUserModel(o.CreatedBy.Name, o.CreatedBy.Initials, o.CreatedBy.Role),
            References = o.References
                .OrderBy(r => r.Id)
                .Select(r => new OrderReferenceModel(r.ReferenceNumber, r.SubNumber, r.Pallets))
                .ToList(),
            Cargo = o.CargoLines
                .OrderBy(c => c.Id)
                .Select(c => new OrderCargoModel(c.UnitType.Name, c.DeclaredQuantity, c.ActualQuantity, c.UnitType.Dimensions))
                .ToList(),
            NextAction = o.NextAction,
            NextActionDueAtUtc = o.NextActionDueAtUtc,
            RequiresClientAction = o.RequiresClientAction,
            AlertMessage = o.Alerts.OrderBy(a => a.Id).Select(a => a.Message).FirstOrDefault(),
            CommentsCount = o.CommentsCount,
            PhotosCount = o.PhotosCount,
            LastPaymentAmount = o.Payments.OrderByDescending(p => p.PaidAtUtc).Select(p => (decimal?)p.Amount).FirstOrDefault(),
            LastInvoiceNumber = o.Payments.OrderByDescending(p => p.PaidAtUtc).Select(p => p.InvoiceNumber).FirstOrDefault()
        };

    public async Task<PagedResult<OrderListItemModel>> GetListAsync(OrderListFilterModel filter, CancellationToken cancellationToken)
    {
        var query = ApplyTab(ApplyFilters(filter), filter.Tab);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.ScheduledAtUtc)
            .ThenByDescending(o => o.Id)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(ListItemProjection)
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderListItemModel>(items, total, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<OrderListItemModel>> GetRecentAsync(int count, CancellationToken cancellationToken) =>
        await dbContext.Orders
            .AsNoTracking()
            .Where(o => o.Status != OrderStatus.Draft)
            .OrderByDescending(o => o.CreatedAtUtc)
            .ThenByDescending(o => o.Id)
            .Take(count)
            .Select(ListItemProjection)
            .ToListAsync(cancellationToken);

    public Task<OrderDetailModel?> GetDetailAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Orders
            .AsNoTracking()
            .Where(o => o.Id == id)
            .Select(o => new OrderDetailModel
            {
                Id = o.Id,
                Number = o.Number,
                Type = o.Type,
                Status = o.Status,
                Purpose = o.Purpose,
                CompanyName = o.Company.Name,
                HubName = o.Hub.Name,
                HubProvince = o.Hub.Province,
                ScheduledAtUtc = o.ScheduledAtUtc,
                Destination = o.Destination,
                CreatedBy = new OrderUserModel(o.CreatedBy.Name, o.CreatedBy.Initials, o.CreatedBy.Role),
                CarrierName = o.Carrier != null ? o.Carrier.Name : null,
                CarrierPhone = o.Carrier != null ? o.Carrier.Phone : null,
                DriverName = o.DriverName,
                ServiceNames = o.ServiceNames,
                TrailerType = o.TrailerType,
                TruckNumber = o.TruckNumber,
                TrailerNumber = o.TrailerNumber,
                Dock = o.Dock,
                AssignedTo = o.AssignedTo,
                WarehouseNote = o.WarehouseNote,
                NextAction = o.NextAction,
                NextActionDueAtUtc = o.NextActionDueAtUtc,
                RequiresClientAction = o.RequiresClientAction,
                ConsolidatedTrailers = o.ConsolidatedTrailers,
                CommentsCount = o.CommentsCount,
                PhotosCount = o.PhotosCount,
                Alerts = o.Alerts.OrderBy(a => a.Id).Select(a => a.Message).ToList(),
                References = o.References
                    .OrderBy(r => r.Id)
                    .Select(r => new OrderReferenceModel(r.ReferenceNumber, r.SubNumber, r.Pallets))
                    .ToList(),
                Cargo = o.CargoLines
                    .OrderBy(c => c.Id)
                    .Select(c => new OrderCargoModel(c.UnitType.Name, c.DeclaredQuantity, c.ActualQuantity, c.UnitType.Dimensions))
                    .ToList(),
                Operations = o.Operations
                    .OrderBy(op => op.AppliedAtUtc)
                    .Select(op => new OrderOperationModel(
                        op.Name, op.IsBillable, op.TrailerNumber, op.Quantity,
                        op.UnitType != null ? op.UnitType.Name : null,
                        op.AppliedAtUtc, op.CommentsCount, op.PhotosCount,
                        op.UnitType != null ? op.UnitType.Dimensions : null))
                    .ToList(),
                Supplies = o.Supplies
                    .OrderBy(s => s.Id)
                    .Select(s => new OrderSupplyModel(s.Supply.Sku, s.Supply.Category, s.Quantity, s.UnitPrice))
                    .ToList(),
                Payments = o.Payments
                    .OrderBy(p => p.PaidAtUtc)
                    .Select(p => new OrderPaymentModel(p.Amount, p.InvoiceNumber, p.PaidAtUtc))
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<OrderTabCountsModel> GetTabCountsAsync(OrderListFilterModel filter, CancellationToken cancellationToken)
    {
        var query = ApplyFilters(filter);

        var all = await ApplyTab(query, OrderTab.All).CountAsync(cancellationToken);
        var crossDock = await ApplyTab(query, OrderTab.CrossDock).CountAsync(cancellationToken);
        var consolidation = await ApplyTab(query, OrderTab.Consolidation).CountAsync(cancellationToken);
        var alerts = await ApplyTab(query, OrderTab.Alerts).CountAsync(cancellationToken);
        var drafts = await ApplyTab(query, OrderTab.Drafts).CountAsync(cancellationToken);

        return new OrderTabCountsModel(all, crossDock, consolidation, alerts, drafts);
    }

    private IQueryable<Order> ApplyFilters(OrderListFilterModel filter)
    {
        var query = dbContext.Orders.AsNoTracking();

        if (filter.Search is not null)
        {
            var pattern = $"%{EscapeLike(filter.Search)}%";
            query = query.Where(o =>
                EF.Functions.ILike(o.Number, pattern, "\\") ||
                EF.Functions.ILike(o.Destination, pattern, "\\") ||
                (o.Carrier != null && EF.Functions.ILike(o.Carrier.Name, pattern, "\\")) ||
                o.References.Any(r => EF.Functions.ILike(r.ReferenceNumber, pattern, "\\")));
        }

        if (filter.HubId is not null)
        {
            query = query.Where(o => o.HubId == filter.HubId);
        }

        if (filter.Status is not null)
        {
            query = query.Where(o => o.Status == filter.Status);
        }

        if (filter.DateFrom is not null)
        {
            var from = filter.DateFrom.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(o => o.ScheduledAtUtc >= from);
        }

        if (filter.DateTo is not null)
        {
            var to = filter.DateTo.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(o => o.ScheduledAtUtc < to);
        }

        return query;
    }

    private static IQueryable<Order> ApplyTab(IQueryable<Order> query, OrderTab tab) => tab switch
    {
        OrderTab.CrossDock => query.Where(o => o.Type == OrderType.CrossDock),
        OrderTab.Consolidation => query.Where(o => o.Type == OrderType.Consolidation),
        OrderTab.Alerts => query.Where(o => o.Alerts.Any()),
        OrderTab.Drafts => query.Where(o => o.Status == OrderStatus.Draft),
        _ => query
    };

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
