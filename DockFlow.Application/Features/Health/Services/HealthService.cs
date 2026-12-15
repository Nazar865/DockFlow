using DockFlow.Application.Common.Exceptions;
using DockFlow.Application.Features.Health.Interfaces;
using DockFlow.Application.Features.Health.Models;

namespace DockFlow.Application.Features.Health.Services;

public sealed class HealthService(IDatabaseHealthChecker databaseHealthChecker) : IHealthService
{
    public async Task<HealthModel> CheckAsync(CancellationToken cancellationToken)
    {
        if (!await databaseHealthChecker.CanConnectAsync(cancellationToken))
        {
            throw new ServiceUnavailableException("The database is unreachable.");
        }

        return new HealthModel(Status: "Healthy", Database: "Up");
    }
}
