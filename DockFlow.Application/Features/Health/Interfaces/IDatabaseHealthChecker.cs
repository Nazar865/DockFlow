namespace DockFlow.Application.Features.Health.Interfaces;

public interface IDatabaseHealthChecker
{
    Task<bool> CanConnectAsync(CancellationToken cancellationToken);
}
