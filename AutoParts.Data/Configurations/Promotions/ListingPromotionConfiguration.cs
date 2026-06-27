using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class ListingPromotionConfiguration : IEntityTypeConfiguration<ListingPromotion>
{
    public void Configure(EntityTypeBuilder<ListingPromotion> builder)
    {
        builder.ToTable("ListingPromotions");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.PromotionPackageId);
        builder.HasIndex(x => x.StartsAt);
        builder.HasIndex(x => x.EndsAt);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.PaymentTransactionId);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.Listing)
            .WithMany()
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PromotionPackage)
            .WithMany(x => x.ListingPromotions)
            .HasForeignKey(x => x.PromotionPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
