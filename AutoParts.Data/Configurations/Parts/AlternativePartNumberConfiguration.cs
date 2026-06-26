using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class AlternativePartNumberConfiguration : IEntityTypeConfiguration<AlternativePartNumber>
{
    public void Configure(EntityTypeBuilder<AlternativePartNumber> builder)
    {
        builder.ToTable("AlternativePartNumbers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.SourceName)
            .HasMaxLength(150);

        builder.HasIndex(x => x.Number);
        builder.HasIndex(x => x.OemNumberId);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.OemNumber)
            .WithMany(x => x.AlternativeNumbers)
            .HasForeignKey(x => x.OemNumberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
