using DockFlow.Api.Contracts.Mappings;
using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Health.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DockFlow.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController(IHealthService healthService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<HealthResponse>> Get(CancellationToken cancellationToken)
    {
        var health = await healthService.CheckAsync(cancellationToken);
        return Ok(health.ToResponse());
    }
}
