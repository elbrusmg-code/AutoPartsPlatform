using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class ListingAutoBumpSubscriptionConfiguration : IEntityTypeConfiguration<ListingAutoBumpSubscription>
{
    public void Configure(EntityTypeBuilder<ListingAutoBumpSubscription> b)
    {
        b.ToTable("ListingAutoBumpSubscriptions", t =>
        {
            t.HasCheckConstraint("CK_AutoBump_Interval", "\"IntervalMinutes\" IN (30,60,120,180,240,360,480,1440)");
            t.HasCheckConstraint("CK_AutoBump_Counts", "\"MaxBumpCount\" > 0 AND \"CompletedBumpCount\" >= 0");
            t.HasCheckConstraint("CK_AutoBump_Dates", "\"EndsAt\" > \"StartsAt\"");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Status).HasMaxLength(20).IsRequired();
        b.Property(x => x.LastError).HasMaxLength(1000);
        b.Property(x => x.LeaseToken).HasMaxLength(100);
        b.Property(x => x.CancelReason).HasMaxLength(500);
        b.HasIndex(x => new { x.Status, x.NextRunAt });
        b.HasIndex(x => x.OwnerUserId);
        b.HasIndex(x => x.ListingId).IsUnique().HasFilter("\"Status\" = 'Active'");
        b.HasOne(x => x.Listing).WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SellerProfile).WithMany().HasForeignKey(x => x.SellerProfileId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PromotionPackage).WithMany().HasForeignKey(x => x.PromotionPackageId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.PromotionPurchase).WithMany().HasForeignKey(x => x.PromotionPurchaseId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LastBumpEvent).WithMany().HasForeignKey(x => x.LastBumpEventId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.LastWorkerRun).WithMany().HasForeignKey(x => x.LastWorkerRunId).OnDelete(DeleteBehavior.Restrict);
    }
}
