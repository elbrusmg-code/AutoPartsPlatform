using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerBrandConfiguration : IEntityTypeConfiguration<SellerBrand>
{
    public void Configure(EntityTypeBuilder<SellerBrand> builder)
    {
        builder.ToTable("SellerBrands");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.BrandId);
        builder.HasIndex(x => new { x.SellerProfileId, x.BrandId })
            .IsUnique();

        builder.HasOne(x => x.SellerProfile)
            .WithMany(x => x.Brands)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Brand)
            .WithMany()
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
