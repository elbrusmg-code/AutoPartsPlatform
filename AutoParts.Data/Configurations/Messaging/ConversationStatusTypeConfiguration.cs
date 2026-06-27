using AutoParts.Core.Entities.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Messaging;

public class ConversationStatusTypeConfiguration : IEntityTypeConfiguration<ConversationStatusType>
{
    public void Configure(EntityTypeBuilder<ConversationStatusType> builder)
    {
        builder.ToTable("ConversationStatusTypes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsSystem);
        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.Conversations)
            .WithOne(x => x.ConversationStatusType)
            .HasForeignKey(x => x.ConversationStatusTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
