using DockFlow.Application.Features.Hubs.Models;

namespace DockFlow.Application.Features.Hubs.Interfaces;

public interface IHubService
{
    Task<IReadOnlyList<HubModel>> GetAllAsync(CancellationToken cancellationToken);
}
