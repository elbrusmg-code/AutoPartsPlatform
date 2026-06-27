using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerProfileStatusHistoryConfiguration : IEntityTypeConfiguration<SellerProfileStatusHistory>
{
    public void Configure(EntityTypeBuilder<SellerProfileStatusHistory> builder)
    {
        builder.ToTable("SellerProfileStatusHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.OldStatus);
        builder.HasIndex(x => x.NewStatus);
        builder.HasIndex(x => x.ChangedByUserId);
        builder.HasIndex(x => x.ChangedAt);

        builder.HasOne(x => x.SellerProfile)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
