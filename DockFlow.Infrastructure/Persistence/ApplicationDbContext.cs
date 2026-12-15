using DockFlow.Application.Domain.Entities;
using DockFlow.Application.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace DockFlow.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Hub> Hubs => Set<Hub>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Carrier> Carriers => Set<Carrier>();
    public DbSet<UnitType> UnitTypes => Set<UnitType>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderReference> OrderReferences => Set<OrderReference>();
    public DbSet<OrderCargoLine> OrderCargoLines => Set<OrderCargoLine>();
    public DbSet<OrderOperation> OrderOperations => Set<OrderOperation>();
    public DbSet<OrderSupply> OrderSupplies => Set<OrderSupply>();
    public DbSet<OrderAlert> OrderAlerts => Set<OrderAlert>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(12, 2);
        configurationBuilder.Properties<OrderType>().HaveConversion<string>();
        configurationBuilder.Properties<OrderStatus>().HaveConversion<string>();
        configurationBuilder.Properties<UserRole>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
