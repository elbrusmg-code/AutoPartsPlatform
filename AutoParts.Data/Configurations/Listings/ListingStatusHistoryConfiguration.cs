using AutoParts.Core.Entities.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Listings;

public class ListingStatusHistoryConfiguration : IEntityTypeConfiguration<ListingStatusHistory>
{
    public void Configure(EntityTypeBuilder<ListingStatusHistory> builder)
    {
        builder.ToTable("ListingStatusHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.OldStatus);
        builder.HasIndex(x => x.NewStatus);
        builder.HasIndex(x => x.ChangedByUserId);
        builder.HasIndex(x => x.ChangedAt);

        builder.HasOne(x => x.Listing)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
