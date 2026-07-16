using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class SellerSubscriptionConfiguration : IEntityTypeConfiguration<SellerSubscription>
{
    public void Configure(EntityTypeBuilder<SellerSubscription> builder)
    {
        builder.ToTable("SellerSubscriptions");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.PromotionPackageId);
        builder.HasIndex(x => x.StartsAt);
        builder.HasIndex(x => x.EndsAt);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.AutoRenew);
        builder.HasIndex(x => x.PaymentTransactionId);
        builder.HasIndex(x => x.CreatedAt);
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.Property(x => x.PackageCodeSnapshot).HasMaxLength(120).IsRequired();
        builder.Property(x => x.PackageNameSnapshot).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PackageTypeSnapshot).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ListingPromotionDiscountPercentSnapshot).HasPrecision(5, 2);
        builder.Property(x => x.CancelReason).HasMaxLength(500);
        builder.Property(x => x.AdminNote).HasMaxLength(1000);
        builder.HasIndex(x => new { x.SellerProfileId, x.PackageTypeSnapshot }).IsUnique().HasFilter("\"Status\" = 'Active' AND NOT \"IsDeleted\"");
        builder.HasIndex(x => new { x.Status, x.EndsAt });

        builder.HasOne(x => x.SellerProfile)
            .WithMany()
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PromotionPackage)
            .WithMany(x => x.SellerSubscriptions)
            .HasForeignKey(x => x.PromotionPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PromotionPurchase).WithMany().HasForeignKey(x => x.PromotionPurchaseId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
