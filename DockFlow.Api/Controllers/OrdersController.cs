using DockFlow.Api.Contracts.Mappings;
using DockFlow.Api.Contracts.Requests;
using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Orders.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DockFlow.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<OrderListItemResponse>>> GetList(
        [FromQuery] OrderListRequest request,
        CancellationToken cancellationToken)
    {
        var result = await orderService.GetListAsync(request.ToModel(), cancellationToken);
        return Ok(result.ToResponse());
    }

    [HttpGet("counts")]
    public async Task<ActionResult<OrderTabCountsResponse>> GetTabCounts(
        [FromQuery] OrderListRequest request,
        CancellationToken cancellationToken)
    {
        var counts = await orderService.GetTabCountsAsync(request.ToModel(), cancellationToken);
        return Ok(counts.ToResponse());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDetailResponse>> GetDetail(int id, CancellationToken cancellationToken)
    {
        var order = await orderService.GetDetailAsync(id, cancellationToken);
        return Ok(order.ToResponse());
    }
}
