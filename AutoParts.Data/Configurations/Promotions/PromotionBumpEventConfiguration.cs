using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionBumpEventConfiguration : IEntityTypeConfiguration<PromotionBumpEvent>
{
    public void Configure(EntityTypeBuilder<PromotionBumpEvent> builder)
    {
        builder.ToTable("PromotionBumpEvents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Source).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Outcome).IsRequired().HasMaxLength(20);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(150);
        builder.Property(x => x.Reason).HasMaxLength(1000);
        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.BumpedAt);
        builder.HasIndex(x => x.Source);
        builder.HasIndex(x => x.IdempotencyKey).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
        builder.HasOne(x => x.Listing).WithMany().HasForeignKey(x => x.ListingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PromotionCreditAccount).WithMany().HasForeignKey(x => x.PromotionCreditAccountId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PromotionCreditLedgerEntry).WithMany().HasForeignKey(x => x.PromotionCreditLedgerEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.PromotionPurchase).WithMany().HasForeignKey(x => x.PromotionPurchaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AutoBumpSubscription).WithMany().HasForeignKey(x => x.AutoBumpSubscriptionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.WorkerRun).WithMany().HasForeignKey(x => x.WorkerRunId).OnDelete(DeleteBehavior.Restrict);
    }
}
