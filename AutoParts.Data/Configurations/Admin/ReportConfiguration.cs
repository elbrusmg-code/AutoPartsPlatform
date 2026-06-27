using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReporterName)
            .HasMaxLength(150);

        builder.Property(x => x.ReporterPhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.ReporterEmail)
            .HasMaxLength(150);

        builder.Property(x => x.TargetEntityName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(3000);

        builder.Property(x => x.ReviewNote)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.ReporterUserId);
        builder.HasIndex(x => x.ReportReasonTypeId);
        builder.HasIndex(x => x.TargetEntityName);
        builder.HasIndex(x => x.TargetEntityId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.ReviewedByUserId);
        builder.HasIndex(x => x.ReviewedAt);

        builder.HasOne(x => x.ReportReasonType)
            .WithMany(x => x.Reports)
            .HasForeignKey(x => x.ReportReasonTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.StatusHistories)
            .WithOne(x => x.Report)
            .HasForeignKey(x => x.ReportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
