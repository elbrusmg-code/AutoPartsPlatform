using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class ReportReasonTypeConfiguration : IEntityTypeConfiguration<ReportReasonType>
{
    public void Configure(EntityTypeBuilder<ReportReasonType> builder)
    {
        builder.ToTable("ReportReasonTypes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.Reports)
            .WithOne(x => x.ReportReasonType)
            .HasForeignKey(x => x.ReportReasonTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
