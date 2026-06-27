using AutoParts.Core.Entities.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Listings;

public class ListingFavoriteConfiguration : IEntityTypeConfiguration<ListingFavorite>
{
    public void Configure(EntityTypeBuilder<ListingFavorite> builder)
    {
        builder.ToTable("ListingFavorites");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => new { x.ListingId, x.UserId })
            .IsUnique();

        builder.HasOne(x => x.Listing)
            .WithMany(x => x.Favorites)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
