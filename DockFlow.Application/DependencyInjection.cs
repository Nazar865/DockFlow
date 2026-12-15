using DockFlow.Application.Features.Hubs.Interfaces;
using DockFlow.Application.Features.Hubs.Services;
using DockFlow.Application.Features.Orders.Interfaces;
using DockFlow.Application.Features.Orders.Services;
using DockFlow.Application.Features.Health.Interfaces;
using DockFlow.Application.Features.Health.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DockFlow.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IHealthService, HealthService>();
        services.AddScoped<IHubService, HubService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
