using DockFlow.Api.Contracts.Responses;
using DockFlow.Application.Features.Hubs.Models;

namespace DockFlow.Api.Contracts.Mappings;

public static class HubContractMappings
{
    public static HubResponse ToResponse(this HubModel model) =>
        new(model.Id, model.Name, model.Province);
}
