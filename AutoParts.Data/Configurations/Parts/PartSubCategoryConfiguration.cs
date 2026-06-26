using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class PartSubCategoryConfiguration : IEntityTypeConfiguration<PartSubCategory>
{
    public void Configure(EntityTypeBuilder<PartSubCategory> builder)
    {
        builder.ToTable("PartSubCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Slug)
            .IsRequired()
            .HasMaxLength(180);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.IconUrl)
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.PartCategoryId, x.Slug })
            .IsUnique();

        builder.HasIndex(x => x.PartCategoryId);
        builder.HasIndex(x => x.Name);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.PartCategory)
            .WithMany(x => x.SubCategories)
            .HasForeignKey(x => x.PartCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Aliases)
            .WithOne(x => x.PartSubCategory)
            .HasForeignKey(x => x.PartSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
