using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class OemNumberConfiguration : IEntityTypeConfiguration<OemNumber>
{
    public void Configure(EntityTypeBuilder<OemNumber> builder)
    {
        builder.ToTable("OemNumbers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Number)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.Number)
            .IsUnique();

        builder.HasIndex(x => x.IsActive);

        builder.HasMany(x => x.AlternativeNumbers)
            .WithOne(x => x.OemNumber)
            .HasForeignKey(x => x.OemNumberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
