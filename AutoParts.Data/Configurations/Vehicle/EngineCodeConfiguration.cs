using AutoParts.Core.Entities.Vehicle;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Vehicle;

public class EngineCodeConfiguration : IEntityTypeConfiguration<EngineCode>
{
    public void Configure(EntityTypeBuilder<EngineCode> builder)
    {
        builder.ToTable("EngineCodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Name)
            .HasMaxLength(150);

        builder.Property(x => x.FuelTypeName)
            .HasMaxLength(100);

        builder.Property(x => x.Displacement)
            .HasMaxLength(50);

        builder.HasIndex(x => new { x.CarModelId, x.Code })
            .IsUnique();

        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.CarGenerationId);
        builder.HasIndex(x => x.Code);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.CarModel)
            .WithMany(x => x.EngineCodes)
            .HasForeignKey(x => x.CarModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CarGeneration)
            .WithMany(x => x.EngineCodes)
            .HasForeignKey(x => x.CarGenerationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
