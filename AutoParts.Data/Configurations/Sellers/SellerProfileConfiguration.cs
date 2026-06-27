using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerProfileConfiguration : IEntityTypeConfiguration<SellerProfile>
{
    public void Configure(EntityTypeBuilder<SellerProfile> builder)
    {
        builder.ToTable("SellerProfiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.Description)
            .HasMaxLength(3000);

        builder.Property(x => x.LogoUrl)
            .HasMaxLength(700);

        builder.Property(x => x.CoverImageUrl)
            .HasMaxLength(700);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.WhatsAppNumber)
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.WebsiteUrl)
            .HasMaxLength(300);

        builder.Property(x => x.InstagramUrl)
            .HasMaxLength(300);

        builder.Property(x => x.FacebookUrl)
            .HasMaxLength(300);

        builder.Property(x => x.TikTokUrl)
            .HasMaxLength(300);

        builder.Property(x => x.AddressLine)
            .HasMaxLength(500);

        builder.Property(x => x.Latitude)
            .HasPrecision(18, 8);

        builder.Property(x => x.Longitude)
            .HasPrecision(18, 8);

        builder.Property(x => x.RejectionReason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.SellerProfileTypeId);
        builder.HasIndex(x => x.OwnerUserId);
        builder.HasIndex(x => x.Slug)
            .IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.CityId);
        builder.HasIndex(x => x.IsVerified);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.SellerProfileType)
            .WithMany(x => x.SellerProfiles)
            .HasForeignKey(x => x.SellerProfileTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Branches)
            .WithOne(x => x.SellerProfile)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.WorkingHours)
            .WithOne(x => x.SellerProfile)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Brands)
            .WithOne(x => x.SellerProfile)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.StatusHistories)
            .WithOne(x => x.SellerProfile)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
