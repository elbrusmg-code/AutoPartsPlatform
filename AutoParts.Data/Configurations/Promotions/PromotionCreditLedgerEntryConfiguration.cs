using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionCreditLedgerEntryConfiguration : IEntityTypeConfiguration<PromotionCreditLedgerEntry>
{
    public void Configure(EntityTypeBuilder<PromotionCreditLedgerEntry> builder)
    {
        builder.ToTable("PromotionCreditLedgerEntries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EntryType).IsRequired().HasMaxLength(40);
        builder.Property(x => x.IdempotencyKey).HasMaxLength(150);
        builder.Property(x => x.Reason).HasMaxLength(1000);
        builder.HasIndex(x => new { x.PromotionCreditAccountId, x.CreatedAt });
        builder.HasIndex(x => x.PromotionPurchaseId);
        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.IdempotencyKey).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
        builder.HasOne(x => x.PromotionPurchase).WithMany().HasForeignKey(x => x.PromotionPurchaseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.ReversalOfEntry).WithMany().HasForeignKey(x => x.ReversalOfEntryId).OnDelete(DeleteBehavior.Restrict);
    }
}
