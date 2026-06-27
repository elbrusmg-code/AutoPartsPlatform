using AutoParts.Core.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Requests;

public class PartRequestImageConfiguration : IEntityTypeConfiguration<PartRequestImage>
{
    public void Configure(EntityTypeBuilder<PartRequestImage> builder)
    {
        builder.ToTable("PartRequestImages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Url)
            .IsRequired()
            .HasMaxLength(700);

        builder.Property(x => x.PublicId)
            .HasMaxLength(300);

        builder.Property(x => x.AltText)
            .HasMaxLength(200);

        builder.HasIndex(x => x.PartRequestId);
        builder.HasIndex(x => x.DisplayOrder);
        builder.HasIndex(x => x.IsMain);

        builder.HasOne(x => x.PartRequest)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
