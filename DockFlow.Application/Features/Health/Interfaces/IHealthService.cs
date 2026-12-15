using DockFlow.Application.Features.Health.Models;

namespace DockFlow.Application.Features.Health.Interfaces;

public interface IHealthService
{
    Task<HealthModel> CheckAsync(CancellationToken cancellationToken);
}
