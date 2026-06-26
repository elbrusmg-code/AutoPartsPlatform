using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class PartCompatibilityConfiguration : IEntityTypeConfiguration<PartCompatibility>
{
    public void Configure(EntityTypeBuilder<PartCompatibility> builder)
    {
        builder.ToTable("PartCompatibilities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Notes)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.BrandId);
        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.CarGenerationId);
        builder.HasIndex(x => x.BodyCodeId);
        builder.HasIndex(x => x.EngineCodeId);
        builder.HasIndex(x => x.PartCategoryId);
        builder.HasIndex(x => x.PartSubCategoryId);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.PartCategory)
            .WithMany()
            .HasForeignKey(x => x.PartCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartSubCategory)
            .WithMany()
            .HasForeignKey(x => x.PartSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Brand)
            .WithMany()
            .HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarModel)
            .WithMany()
            .HasForeignKey(x => x.CarModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarGeneration)
            .WithMany()
            .HasForeignKey(x => x.CarGenerationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BodyCode)
            .WithMany()
            .HasForeignKey(x => x.BodyCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EngineCode)
            .WithMany()
            .HasForeignKey(x => x.EngineCodeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
