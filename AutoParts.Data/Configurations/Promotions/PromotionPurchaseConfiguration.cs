using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionPurchaseConfiguration : IEntityTypeConfiguration<PromotionPurchase>
{
    public void Configure(EntityTypeBuilder<PromotionPurchase> builder)
    {
        builder.ToTable("PromotionPurchases");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TargetType).IsRequired().HasMaxLength(50);
        builder.Property(x => x.PackageCodeSnapshot).IsRequired().HasMaxLength(100);
        builder.Property(x => x.PackageNameSnapshot).IsRequired().HasMaxLength(200);
        builder.Property(x => x.PackageTypeSnapshot).IsRequired().HasMaxLength(50);
        builder.Property(x => x.PlanCodeSnapshot).HasMaxLength(120);
        builder.Property(x => x.PlanLabelSnapshot).HasMaxLength(120);
        builder.Property(x => x.TargetTypeSnapshot).IsRequired().HasMaxLength(50);
        builder.Property(x => x.PriceSnapshot).HasPrecision(18, 2);
        builder.Property(x => x.CurrencySnapshot).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Status).IsRequired().HasMaxLength(30);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(150);
        builder.Property(x => x.AdminNote).HasMaxLength(2000);
        builder.HasIndex(x => x.PurchaserUserId);
        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.PromotionPackageId);
        builder.HasIndex(x => x.PromotionPackagePlanId);
        builder.HasIndex(x => x.PaymentTransactionId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.IdempotencyKey).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
        builder.HasOne(x => x.PromotionPackage).WithMany().HasForeignKey(x => x.PromotionPackageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PromotionPackagePlan).WithMany().HasForeignKey(x => x.PromotionPackagePlanId).OnDelete(DeleteBehavior.Restrict);
    }
}
