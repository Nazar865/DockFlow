using DockFlow.Application.Features.Health.Interfaces;

namespace DockFlow.Infrastructure.Persistence;

public sealed class DatabaseHealthChecker(ApplicationDbContext dbContext) : IDatabaseHealthChecker
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken) =>
        dbContext.Database.CanConnectAsync(cancellationToken);
}
