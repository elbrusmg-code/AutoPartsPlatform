using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerProfileTypeConfiguration : IEntityTypeConfiguration<SellerProfileType>
{
    public void Configure(EntityTypeBuilder<SellerProfileType> builder)
    {
        builder.ToTable("SellerProfileTypes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.IconUrl)
            .HasMaxLength(500);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.SellerProfiles)
            .WithOne(x => x.SellerProfileType)
            .HasForeignKey(x => x.SellerProfileTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
