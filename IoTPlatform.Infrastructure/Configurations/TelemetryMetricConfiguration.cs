using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Infrastructure.Configurations;

public class TelemetryMetricConfiguration
    : IEntityTypeConfiguration<TelemetryMetric>
{
    public void Configure(
        EntityTypeBuilder<TelemetryMetric> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.MetricName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne<DeviceAsset>()
            .WithMany(x => x.TelemetryMetrics)
            .HasForeignKey(x => x.DeviceAssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}