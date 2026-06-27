using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class AdminActionLogConfiguration : IEntityTypeConfiguration<AdminActionLog>
{
    public void Configure(EntityTypeBuilder<AdminActionLog> builder)
    {
        builder.ToTable("AdminActionLogs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActionCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.TargetEntityName)
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.Property(x => x.IpAddress)
            .HasMaxLength(100);

        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);

        builder.HasIndex(x => x.AdminUserId);
        builder.HasIndex(x => x.ActionCode);
        builder.HasIndex(x => x.TargetEntityName);
        builder.HasIndex(x => x.TargetEntityId);
        builder.HasIndex(x => x.CreatedAt);
    }
}
