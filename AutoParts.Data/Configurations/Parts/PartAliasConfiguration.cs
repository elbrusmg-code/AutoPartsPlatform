using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class PartAliasConfiguration : IEntityTypeConfiguration<PartAlias>
{
    public void Configure(EntityTypeBuilder<PartAlias> builder)
    {
        builder.ToTable("PartAliases");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Keyword)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.NormalizedKeyword)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.LanguageCode)
            .HasMaxLength(10);

        builder.HasIndex(x => x.NormalizedKeyword);
        builder.HasIndex(x => x.LanguageCode);
        builder.HasIndex(x => x.IsActive);

        builder.HasIndex(x => new
            {
                x.NormalizedKeyword,
                x.LanguageCode,
                x.PartCategoryId,
                x.PartSubCategoryId
            })
            .IsUnique();

        builder.HasOne(x => x.PartCategory)
            .WithMany(x => x.Aliases)
            .HasForeignKey(x => x.PartCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartSubCategory)
            .WithMany(x => x.Aliases)
            .HasForeignKey(x => x.PartSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
