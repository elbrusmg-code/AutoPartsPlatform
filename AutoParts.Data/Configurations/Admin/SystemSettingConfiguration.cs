using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("SystemSettings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ValueType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.GroupName)
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.Key)
            .IsUnique();

        builder.HasIndex(x => x.ValueType);
        builder.HasIndex(x => x.GroupName);
        builder.HasIndex(x => x.IsPublic);
        builder.HasIndex(x => x.IsEditable);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
