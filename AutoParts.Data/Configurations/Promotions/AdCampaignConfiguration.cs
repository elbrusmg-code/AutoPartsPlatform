using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class AdCampaignConfiguration : IEntityTypeConfiguration<AdCampaign>
{
    public void Configure(EntityTypeBuilder<AdCampaign> builder)
    {
        builder.ToTable("AdCampaigns");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.ImageUrl)
            .HasMaxLength(700);

        builder.Property(x => x.MobileImageUrl)
            .HasMaxLength(700);

        builder.Property(x => x.TargetUrl)
            .HasMaxLength(700);

        builder.HasIndex(x => x.AdPlacementId);
        builder.HasIndex(x => x.StartsAt);
        builder.HasIndex(x => x.EndsAt);
        builder.HasIndex(x => x.Priority);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.ViewCount);
        builder.HasIndex(x => x.ClickCount);
        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.PaymentTransactionId);

        builder.HasOne(x => x.AdPlacement)
            .WithMany(x => x.Campaigns)
            .HasForeignKey(x => x.AdPlacementId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
