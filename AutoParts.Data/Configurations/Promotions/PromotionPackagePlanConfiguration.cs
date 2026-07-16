using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public sealed class PromotionPackagePlanConfiguration : IEntityTypeConfiguration<PromotionPackagePlan>
{
    public void Configure(EntityTypeBuilder<PromotionPackagePlan> b)
    {
        b.ToTable("PromotionPackagePlans");
        b.HasKey(x => x.Id);
        b.Property(x => x.Label).HasMaxLength(120).IsRequired();
        b.Property(x => x.Code).HasMaxLength(120).IsRequired();
        b.Property(x => x.Price).HasPrecision(18, 2);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasIndex(x => x.Code).IsUnique().HasFilter("\"IsDeleted\" = FALSE");
        b.HasIndex(x => new { x.PromotionPackageId, x.DisplayOrder });
        b.HasOne(x => x.PromotionPackage).WithMany(x => x.Plans).HasForeignKey(x => x.PromotionPackageId).OnDelete(DeleteBehavior.Restrict);
    }
}
