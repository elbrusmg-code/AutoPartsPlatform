using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class AdPlacementConfiguration : IEntityTypeConfiguration<AdPlacement>
{
    public void Configure(EntityTypeBuilder<AdPlacement> builder)
    {
        builder.ToTable("AdPlacements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.Platform)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.Platform);
        builder.HasIndex(x => x.Width);
        builder.HasIndex(x => x.Height);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.Campaigns)
            .WithOne(x => x.AdPlacement)
            .HasForeignKey(x => x.AdPlacementId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
