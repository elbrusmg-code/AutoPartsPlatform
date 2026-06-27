using AutoParts.Core.Entities.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Messaging;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Subject)
            .HasMaxLength(250);

        builder.Property(x => x.LastMessagePreview)
            .HasMaxLength(500);

        builder.HasIndex(x => x.BuyerUserId);
        builder.HasIndex(x => x.SellerUserId);
        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.ListingId);
        builder.HasIndex(x => x.PartRequestId);
        builder.HasIndex(x => x.SellerOfferId);
        builder.HasIndex(x => x.ConversationStatusTypeId);
        builder.HasIndex(x => x.LastMessageAt);
        builder.HasIndex(x => x.IsBuyerArchived);
        builder.HasIndex(x => x.IsSellerArchived);
        builder.HasIndex(x => x.CreatedAt);

        builder.HasOne(x => x.SellerProfile)
            .WithMany()
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Listing)
            .WithMany()
            .HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartRequest)
            .WithMany()
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SellerOffer)
            .WithMany()
            .HasForeignKey(x => x.SellerOfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ConversationStatusType)
            .WithMany(x => x.Conversations)
            .HasForeignKey(x => x.ConversationStatusTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Messages)
            .WithOne(x => x.Conversation)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Participants)
            .WithOne(x => x.Conversation)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
