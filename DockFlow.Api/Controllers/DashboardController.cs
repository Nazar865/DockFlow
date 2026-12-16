using DockFlow.Api.Contracts.Mappings;
using DockFlow.Api.Contracts.Requests;
using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Dashboard.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DockFlow.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get(
        [FromQuery] DashboardRequest request,
        CancellationToken cancellationToken)
    {
        var dashboard = await dashboardService.GetAsync(request.Period, cancellationToken);
        return Ok(dashboard.ToResponse());
    }
}
