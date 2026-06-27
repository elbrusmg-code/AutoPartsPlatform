using AutoParts.Core.Entities.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Localization;

public class SeoMetadataConfiguration : IEntityTypeConfiguration<SeoMetadata>
{
    public void Configure(EntityTypeBuilder<SeoMetadata> builder)
    {
        builder.ToTable("SeoMetadata");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PageCode)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.EntityName)
            .HasMaxLength(150);

        builder.Property(x => x.Title)
            .HasMaxLength(250);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.Keywords)
            .HasMaxLength(500);

        builder.Property(x => x.OgTitle)
            .HasMaxLength(250);

        builder.Property(x => x.OgDescription)
            .HasMaxLength(500);

        builder.Property(x => x.OgImageUrl)
            .HasMaxLength(700);

        builder.HasIndex(x => x.LanguageId);
        builder.HasIndex(x => x.PageCode);
        builder.HasIndex(x => x.EntityName);
        builder.HasIndex(x => x.EntityId);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => new { x.PageCode, x.LanguageId });
        builder.HasIndex(x => new { x.EntityName, x.EntityId, x.LanguageId });

        builder.HasOne(x => x.Language)
            .WithMany()
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
