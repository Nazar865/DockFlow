using DockFlow.Api.Contracts.Mappings;
using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Hubs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DockFlow.Api.Controllers;

[ApiController]
[Route("api/hubs")]
public sealed class HubsController(IHubService hubService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<HubResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var hubs = await hubService.GetAllAsync(cancellationToken);
        return Ok(hubs.Select(h => h.ToResponse()).ToList());
    }
}
