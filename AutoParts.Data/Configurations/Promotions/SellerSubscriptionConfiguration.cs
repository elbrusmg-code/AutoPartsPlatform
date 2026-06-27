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

        builder.HasOne(x => x.SellerProfile)
            .WithMany()
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PromotionPackage)
            .WithMany(x => x.SellerSubscriptions)
            .HasForeignKey(x => x.PromotionPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
