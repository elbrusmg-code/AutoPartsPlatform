using AutoParts.Core.Entities.Vehicle;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Vehicle;

public class CarGenerationConfiguration : IEntityTypeConfiguration<CarGeneration>
{
    public void Configure(EntityTypeBuilder<CarGeneration> builder)
    {
        builder.ToTable("CarGenerations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.MainCode)
            .HasMaxLength(50);

        builder.HasIndex(x => new { x.CarModelId, x.Name })
            .IsUnique();

        builder.HasIndex(x => x.CarModelId);
        builder.HasIndex(x => x.MainCode);
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.CarModel)
            .WithMany(x => x.Generations)
            .HasForeignKey(x => x.CarModelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.BodyCodes)
            .WithOne(x => x.CarGeneration)
            .HasForeignKey(x => x.CarGenerationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.EngineCodes)
            .WithOne(x => x.CarGeneration)
            .HasForeignKey(x => x.CarGenerationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
