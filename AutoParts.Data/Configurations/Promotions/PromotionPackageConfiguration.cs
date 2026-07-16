using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionPackageConfiguration : IEntityTypeConfiguration<PromotionPackage>
{
    public void Configure(EntityTypeBuilder<PromotionPackage> builder)
    {
        builder.ToTable("PromotionPackages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.PackageType).IsRequired().HasMaxLength(50);

        builder.Property(x => x.TargetType)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(x => x.PromotionTypeCode)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Featured");

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.FuturePrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.AllowedSellerType).HasMaxLength(50);
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.TargetType);
        builder.HasIndex(x => x.PackageType);
        builder.HasIndex(x => x.PromotionTypeCode);
        builder.HasIndex(x => x.CurrencyId);
        builder.HasIndex(x => x.DurationDays);
        builder.HasIndex(x => x.IsFreeCurrently);
        builder.HasIndex(x => x.MakesVip);
        builder.HasIndex(x => x.MakesFeatured);
        builder.HasIndex(x => x.MovesToTop);
        builder.HasIndex(x => x.HighlightsListing);
        builder.HasIndex(x => x.ListingLimit);
        builder.HasIndex(x => x.AllowsStatistics);
        builder.HasIndex(x => x.AllowsPartRequestOffers);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.ListingPromotions)
            .WithOne(x => x.PromotionPackage)
            .HasForeignKey(x => x.PromotionPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.SellerSubscriptions)
            .WithOne(x => x.PromotionPackage)
            .HasForeignKey(x => x.PromotionPackageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
