using AutoParts.Core.Entities.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Messaging;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Body)
            .HasMaxLength(5000);

        builder.HasIndex(x => x.ConversationId);
        builder.HasIndex(x => x.SenderUserId);
        builder.HasIndex(x => x.MessageTypeId);
        builder.HasIndex(x => x.IsSystemMessage);
        builder.HasIndex(x => x.SentAt);
        builder.HasIndex(x => x.DeliveredAt);
        builder.HasIndex(x => x.ReadAt);

        builder.HasOne(x => x.Conversation)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MessageType)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.MessageTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Attachments)
            .WithOne(x => x.Message)
            .HasForeignKey(x => x.MessageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
