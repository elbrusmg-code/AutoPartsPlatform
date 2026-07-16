using AutoParts.Core.Entities.Listings;
using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Listings;

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> builder)
    {
        builder.ToTable("Listings");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.Description)
            .HasMaxLength(5000);

        builder.Property(x => x.PartName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.ConditionName)
            .HasMaxLength(150);

        builder.Property(x => x.OemCode)
            .HasMaxLength(100);

        builder.Property(x => x.AlternativeCode)
            .HasMaxLength(100);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.Slug);
        builder.HasIndex(x => x.PartName);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.BrandId);
        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.CarGenerationId);
        builder.HasIndex(x => x.BodyCodeId);
        builder.HasIndex(x => x.EngineCodeId);
        builder.HasIndex(x => x.PartCategoryId);
        builder.HasIndex(x => x.PartSubCategoryId);
        builder.HasIndex(x => x.CityId);
        builder.HasIndex(x => x.CurrencyId);
        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.CreatedByUserId);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.LastBumpedAt);
        builder.HasIndex(x => x.Price);
        builder.HasIndex(x => x.IsVip);
        builder.HasIndex(x => x.IsFeatured);

        builder.HasOne(x => x.Brand)
            .WithMany()
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarModel)
            .WithMany()
            .HasForeignKey(x => x.CarModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarGeneration)
            .WithMany()
            .HasForeignKey(x => x.CarGenerationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BodyCode)
            .WithMany()
            .HasForeignKey(x => x.BodyCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EngineCode)
            .WithMany()
            .HasForeignKey(x => x.EngineCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartCategory)
            .WithMany()
            .HasForeignKey(x => x.PartCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartSubCategory)
            .WithMany()
            .HasForeignKey(x => x.PartSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<SellerProfile>()
            .WithMany()
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Contact)
            .WithOne(x => x.Listing)
            .HasForeignKey<ListingContact>(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Images)
            .WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Favorites)
            .WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.StatusHistories)
            .WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Views)
            .WithOne(x => x.Listing)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
