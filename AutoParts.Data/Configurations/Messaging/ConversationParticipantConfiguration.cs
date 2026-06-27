using AutoParts.Core.Entities.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Messaging;

public class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
    {
        builder.ToTable("ConversationParticipants");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ConversationId);
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => new { x.ConversationId, x.UserId })
            .IsUnique();
        builder.HasIndex(x => x.IsMuted);
        builder.HasIndex(x => x.IsArchived);
        builder.HasIndex(x => x.LastReadAt);
        builder.HasIndex(x => x.JoinedAt);

        builder.HasOne(x => x.Conversation)
            .WithMany(x => x.Participants)
            .HasForeignKey(x => x.ConversationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
