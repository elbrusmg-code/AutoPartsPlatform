using AutoParts.Core.Entities.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Localization;

public class StaticContentConfiguration : IEntityTypeConfiguration<StaticContent>
{
    public void Configure(EntityTypeBuilder<StaticContent> builder)
    {
        builder.ToTable("StaticContents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(x => x.Slug)
            .HasMaxLength(250);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasIndex(x => x.Slug);
        builder.HasIndex(x => x.IsPublished);
        builder.HasIndex(x => x.IsSystem);
        builder.HasIndex(x => x.DisplayOrder);

        builder.HasMany(x => x.Translations)
            .WithOne(x => x.StaticContent)
            .HasForeignKey(x => x.StaticContentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
