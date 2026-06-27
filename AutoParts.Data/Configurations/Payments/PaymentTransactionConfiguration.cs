using AutoParts.Core.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Payments;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("PaymentTransactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransactionNumber)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.PurposeType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.StatusCode)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(x => x.ProviderReference)
            .HasMaxLength(200);

        builder.Property(x => x.FailureReason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.PaymentProviderId);
        builder.HasIndex(x => x.TransactionNumber)
            .IsUnique();
        builder.HasIndex(x => x.PurposeType);
        builder.HasIndex(x => x.ListingPromotionId);
        builder.HasIndex(x => x.SellerSubscriptionId);
        builder.HasIndex(x => x.AdCampaignId);
        builder.HasIndex(x => x.CurrencyId);
        builder.HasIndex(x => x.StatusCode);
        builder.HasIndex(x => x.ProviderReference);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.PaidAt);
        builder.HasIndex(x => x.FailedAt);

        builder.HasOne(x => x.PaymentProvider)
            .WithMany()
            .HasForeignKey(x => x.PaymentProviderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
