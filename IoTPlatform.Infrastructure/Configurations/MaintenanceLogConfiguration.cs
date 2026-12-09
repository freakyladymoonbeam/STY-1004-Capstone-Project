using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Infrastructure.Configurations;

public class MaintenanceLogConfiguration
    : IEntityTypeConfiguration<MaintenanceLog>
{
    public void Configure(
        EntityTypeBuilder<MaintenanceLog> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Technician)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.HasOne<DeviceAsset>()
            .WithMany(x => x.MaintenanceLogs)
            .HasForeignKey(x => x.DeviceAssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}