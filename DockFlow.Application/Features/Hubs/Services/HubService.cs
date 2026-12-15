using DockFlow.Application.Features.Hubs.Interfaces;
using DockFlow.Application.Features.Hubs.Models;

namespace DockFlow.Application.Features.Hubs.Services;

public sealed class HubService(IHubRepository hubRepository) : IHubService
{
    public Task<IReadOnlyList<HubModel>> GetAllAsync(CancellationToken cancellationToken) =>
        hubRepository.GetAllAsync(cancellationToken);
}
