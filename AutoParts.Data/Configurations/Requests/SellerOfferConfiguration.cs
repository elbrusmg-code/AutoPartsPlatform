using AutoParts.Core.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Requests;

public class SellerOfferConfiguration : IEntityTypeConfiguration<SellerOffer>
{
    public void Configure(EntityTypeBuilder<SellerOffer> builder)
    {
        builder.ToTable("SellerOffers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(3000);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.ConditionName)
            .HasMaxLength(150);

        builder.Property(x => x.OemCode)
            .HasMaxLength(100);

        builder.Property(x => x.AlternativeCode)
            .HasMaxLength(100);

        builder.Property(x => x.WarrantyNote)
            .HasMaxLength(1000);

        builder.Property(x => x.DeliveryNote)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.PartRequestId);
        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.Price);
        builder.HasIndex(x => x.CurrencyId);
        builder.HasIndex(x => x.ExpiresAt);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.PartRequest)
            .WithMany(x => x.Offers)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SellerProfile)
            .WithMany()
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Images)
            .WithOne(x => x.SellerOffer)
            .HasForeignKey(x => x.SellerOfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
