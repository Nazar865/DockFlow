using DockFlow.Application.Features.Dashboard.Interfaces;
using DockFlow.Application.Features.Hubs.Interfaces;
using DockFlow.Application.Features.Orders.Interfaces;
using DockFlow.Infrastructure.Persistence.Repositories;
using DockFlow.Application.Features.Health.Interfaces;
using DockFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DockFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddScoped<IHubRepository, HubRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        return services;
    }
}
