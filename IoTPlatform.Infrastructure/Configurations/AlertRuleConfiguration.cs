using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IoTPlatform.Domain.Entities;

namespace IoTPlatform.Infrastructure.Configurations;

public class AlertRuleConfiguration
    : IEntityTypeConfiguration<AlertRule>
{
    public void Configure(
        EntityTypeBuilder<AlertRule> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.RuleName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne<DeviceAsset>()
            .WithMany(x => x.AlertRules)
            .HasForeignKey(x => x.DeviceAssetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}