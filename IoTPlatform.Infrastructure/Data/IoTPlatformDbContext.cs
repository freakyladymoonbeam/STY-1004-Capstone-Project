using Microsoft.EntityFrameworkCore;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Infrastructure.Data;

public class IoTPlatformDbContext : DbContext
{
    public IoTPlatformDbContext(
        DbContextOptions<IoTPlatformDbContext> options)
        : base(options)
    {
    }

    public DbSet<DeviceAsset> DeviceAssets => Set<DeviceAsset>();

    public DbSet<TelemetryMetric> TelemetryMetrics => Set<TelemetryMetric>();

    public DbSet<AlertRule> AlertRules => Set<AlertRule>();

    public DbSet<MaintenanceLog> MaintenanceLogs => Set<MaintenanceLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(IoTPlatformDbContext).Assembly);
    }
}