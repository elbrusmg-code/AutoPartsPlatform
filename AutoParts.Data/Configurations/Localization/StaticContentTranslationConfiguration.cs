using AutoParts.Core.Entities.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Localization;

public class StaticContentTranslationConfiguration : IEntityTypeConfiguration<StaticContentTranslation>
{
    public void Configure(EntityTypeBuilder<StaticContentTranslation> builder)
    {
        builder.ToTable("StaticContentTranslations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.Slug)
            .HasMaxLength(250);

        builder.Property(x => x.SeoTitle)
            .HasMaxLength(250);

        builder.Property(x => x.SeoDescription)
            .HasMaxLength(500);

        builder.HasIndex(x => x.StaticContentId);
        builder.HasIndex(x => x.LanguageId);
        builder.HasIndex(x => x.Slug);
        builder.HasIndex(x => x.IsPublished);

        builder.HasIndex(x => new { x.StaticContentId, x.LanguageId })
            .IsUnique();

        builder.HasOne(x => x.StaticContent)
            .WithMany(x => x.Translations)
            .HasForeignKey(x => x.StaticContentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Language)
            .WithMany()
            .HasForeignKey(x => x.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
