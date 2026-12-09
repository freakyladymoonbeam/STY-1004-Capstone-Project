using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Infrastructure.Configurations;

public class DeviceAssetConfiguration
    : IEntityTypeConfiguration<DeviceAsset>
{
    public void Configure(
        EntityTypeBuilder<DeviceAsset> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SerialNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(x => x.SerialNumber)
            .IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Status)
            .IsRequired();
    }
}