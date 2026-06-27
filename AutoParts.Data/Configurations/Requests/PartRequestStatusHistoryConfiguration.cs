using AutoParts.Core.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Requests;

public class PartRequestStatusHistoryConfiguration : IEntityTypeConfiguration<PartRequestStatusHistory>
{
    public void Configure(EntityTypeBuilder<PartRequestStatusHistory> builder)
    {
        builder.ToTable("PartRequestStatusHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.PartRequestId);
        builder.HasIndex(x => x.OldStatus);
        builder.HasIndex(x => x.NewStatus);
        builder.HasIndex(x => x.ChangedByUserId);
        builder.HasIndex(x => x.ChangedAt);

        builder.HasOne(x => x.PartRequest)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
