using DockFlow.Application.Features.Hubs.Interfaces;
using DockFlow.Application.Features.Hubs.Models;
using Microsoft.EntityFrameworkCore;

namespace DockFlow.Infrastructure.Persistence.Repositories;

public sealed class HubRepository(ApplicationDbContext dbContext) : IHubRepository
{
    public async Task<IReadOnlyList<HubModel>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Hubs
            .AsNoTracking()
            .OrderBy(h => h.Name)
            .Select(h => new HubModel(h.Id, h.Name, h.Province))
            .ToListAsync(cancellationToken);
}
