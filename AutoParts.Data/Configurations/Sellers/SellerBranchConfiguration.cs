using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerBranchConfiguration : IEntityTypeConfiguration<SellerBranch>
{
    public void Configure(EntityTypeBuilder<SellerBranch> builder)
    {
        builder.ToTable("SellerBranches");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.AddressLine)
            .HasMaxLength(500);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.WhatsAppNumber)
            .HasMaxLength(30);

        builder.Property(x => x.Latitude)
            .HasPrecision(18, 8);

        builder.Property(x => x.Longitude)
            .HasPrecision(18, 8);

        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.CityId);
        builder.HasIndex(x => x.IsMain);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.SellerProfile)
            .WithMany(x => x.Branches)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
