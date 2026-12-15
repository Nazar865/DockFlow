using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Health.Models;

namespace DockFlow.Api.Contracts.Mappings;

public static class HealthContractMappings
{
    public static HealthResponse ToResponse(this HealthModel model) =>
        new(model.Status, model.Database);
}
