using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class ReportStatusHistoryConfiguration : IEntityTypeConfiguration<ReportStatusHistory>
{
    public void Configure(EntityTypeBuilder<ReportStatusHistory> builder)
    {
        builder.ToTable("ReportStatusHistories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ReportId);
        builder.HasIndex(x => x.OldStatus);
        builder.HasIndex(x => x.NewStatus);
        builder.HasIndex(x => x.ChangedByUserId);
        builder.HasIndex(x => x.ChangedAt);

        builder.HasOne(x => x.Report)
            .WithMany(x => x.StatusHistories)
            .HasForeignKey(x => x.ReportId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
