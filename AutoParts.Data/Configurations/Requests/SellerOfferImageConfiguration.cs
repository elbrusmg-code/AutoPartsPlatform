using AutoParts.Core.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Requests;

public class SellerOfferImageConfiguration : IEntityTypeConfiguration<SellerOfferImage>
{
    public void Configure(EntityTypeBuilder<SellerOfferImage> builder)
    {
        builder.ToTable("SellerOfferImages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(700);

        builder.Property(x => x.PublicId)
            .HasMaxLength(300);

        builder.Property(x => x.AltText)
            .HasMaxLength(200);

        builder.HasIndex(x => x.SellerOfferId);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsMain);

        builder.HasOne(x => x.SellerOffer)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.SellerOfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
