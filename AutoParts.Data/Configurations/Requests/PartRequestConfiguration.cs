using AutoParts.Core.Entities.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Requests;

public class PartRequestConfiguration : IEntityTypeConfiguration<PartRequest>
{
    public void Configure(EntityTypeBuilder<PartRequest> builder)
    {
        builder.ToTable("PartRequests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ContactName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.WhatsAppNumber)
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.PartName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Description)
            .HasMaxLength(3000);

        builder.Property(x => x.OemCode)
            .HasMaxLength(100);

        builder.Property(x => x.AlternativeCode)
            .HasMaxLength(100);

        builder.Property(x => x.PreferredConditionName)
            .HasMaxLength(150);

        builder.Property(x => x.MaxBudget)
            .HasPrecision(18, 2);

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.BrandId);
        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.CarGenerationId);
        builder.HasIndex(x => x.BodyCodeId);
        builder.HasIndex(x => x.EngineCodeId);
        builder.HasIndex(x => x.PartCategoryId);
        builder.HasIndex(x => x.PartSubCategoryId);
        builder.HasIndex(x => x.CityId);
        builder.HasIndex(x => x.CurrencyId);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.ExpiresAt);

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

        builder.HasOne(x => x.PartCategory)
            .WithMany()
            .HasForeignKey(x => x.PartCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PartSubCategory)
            .WithMany()
            .HasForeignKey(x => x.PartSubCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Images)
            .WithOne(x => x.PartRequest)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Offers)
            .WithOne(x => x.PartRequest)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.StatusHistories)
            .WithOne(x => x.PartRequest)
            .HasForeignKey(x => x.PartRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
