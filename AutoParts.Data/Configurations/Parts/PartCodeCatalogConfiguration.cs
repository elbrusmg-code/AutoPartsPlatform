using AutoParts.Core.Entities.Parts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Parts;

public class PartCodeCatalogItemConfiguration : IEntityTypeConfiguration<PartCodeCatalogItem>
{
    public void Configure(EntityTypeBuilder<PartCodeCatalogItem> b)
    {
        b.ToTable("PartCodeCatalogItems"); b.HasKey(x => x.Id);
        b.Property(x => x.PrimaryCode).HasMaxLength(150).IsRequired();
        b.Property(x => x.NormalizedPrimaryCode).HasMaxLength(150).IsRequired();
        b.Property(x => x.PartName).HasMaxLength(300).IsRequired();
        b.Property(x => x.BrandName).HasMaxLength(150); b.Property(x => x.Notes).HasMaxLength(2000);
        b.Property(x => x.ConfidenceScore).HasPrecision(5, 2);
        b.HasIndex(x => x.NormalizedPrimaryCode).IsUnique(); b.HasIndex(x => new { x.IsActive, x.VerificationStatus });
        b.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.SubCategory).WithMany().HasForeignKey(x => x.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PartCodeAliasConfiguration : IEntityTypeConfiguration<PartCodeAlias>
{
    public void Configure(EntityTypeBuilder<PartCodeAlias> b)
    {
        b.ToTable("PartCodeAliases"); b.HasKey(x => x.Id);
        b.Property(x => x.Code).HasMaxLength(150).IsRequired(); b.Property(x => x.NormalizedCode).HasMaxLength(150).IsRequired();
        b.HasIndex(x => x.NormalizedCode); b.HasIndex(x => new { x.PartCodeCatalogItemId, x.NormalizedCode }).IsUnique();
        b.HasOne(x => x.PartCodeCatalogItem).WithMany(x => x.Aliases).HasForeignKey(x => x.PartCodeCatalogItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class PartCodeFitmentConfiguration : IEntityTypeConfiguration<PartCodeFitment>
{
    public void Configure(EntityTypeBuilder<PartCodeFitment> b)
    {
        b.ToTable("PartCodeFitments"); b.HasKey(x => x.Id); b.Property(x => x.Notes).HasMaxLength(1000);
        b.HasIndex(x => new { x.BrandId, x.CarModelId, x.CarGenerationId, x.BodyCodeId, x.EngineCodeId });
        b.HasOne(x => x.PartCodeCatalogItem).WithMany(x => x.Fitments).HasForeignKey(x => x.PartCodeCatalogItemId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Brand).WithMany().HasForeignKey(x => x.BrandId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CarModel).WithMany().HasForeignKey(x => x.CarModelId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.CarGeneration).WithMany().HasForeignKey(x => x.CarGenerationId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.BodyCode).WithMany().HasForeignKey(x => x.BodyCodeId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.EngineCode).WithMany().HasForeignKey(x => x.EngineCodeId).OnDelete(DeleteBehavior.Restrict);
        b.HasQueryFilter(x => !x.IsDeleted);
    }
}
