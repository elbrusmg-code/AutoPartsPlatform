using AutoParts.Core.Entities.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Listings;

public class ListingFitmentConfiguration : IEntityTypeConfiguration<ListingFitment>
{
    public void Configure(EntityTypeBuilder<ListingFitment> builder)
    {
        builder.ToTable("ListingFitments");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ListingId)
            .HasDatabaseName("IX_ListingFitments_ListingId_All");
        builder.HasIndex(x => x.BrandId);
        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.CarGenerationId);
        builder.HasIndex(x => x.BodyCodeId);
        builder.HasIndex(x => x.EngineCodeId);
        builder.HasIndex(x => x.ListingId)
            .IsUnique()
            .HasDatabaseName("UX_ListingFitments_PrimaryListingId")
            .HasFilter("\"IsPrimary\" = TRUE");

        builder.HasOne(x => x.Listing).WithMany(x => x.Fitments)
            .HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Brand).WithMany()
            .HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CarModel).WithMany()
            .HasForeignKey(x => x.CarModelId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CarGeneration).WithMany()
            .HasForeignKey(x => x.CarGenerationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.BodyCode).WithMany()
            .HasForeignKey(x => x.BodyCodeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.EngineCode).WithMany()
            .HasForeignKey(x => x.EngineCodeId).OnDelete(DeleteBehavior.Restrict);
    }
}
