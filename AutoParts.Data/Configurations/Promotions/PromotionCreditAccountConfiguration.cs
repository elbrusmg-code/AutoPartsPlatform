using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionCreditAccountConfiguration : IEntityTypeConfiguration<PromotionCreditAccount>
{
    public void Configure(EntityTypeBuilder<PromotionCreditAccount> builder)
    {
        builder.ToTable("PromotionCreditAccounts", table => table.HasCheckConstraint("CK_PromotionCreditAccounts_Balance", "\"Balance\" >= 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CreditType).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Version).IsRowVersion();
        builder.HasIndex(x => new { x.OwnerUserId, x.CreditType }).IsUnique().HasFilter("\"OwnerUserId\" IS NOT NULL AND \"SellerProfileId\" IS NULL");
        builder.HasIndex(x => new { x.SellerProfileId, x.CreditType }).IsUnique().HasFilter("\"SellerProfileId\" IS NOT NULL");
        builder.HasMany(x => x.LedgerEntries).WithOne(x => x.PromotionCreditAccount).HasForeignKey(x => x.PromotionCreditAccountId).OnDelete(DeleteBehavior.Restrict);
    }
}
