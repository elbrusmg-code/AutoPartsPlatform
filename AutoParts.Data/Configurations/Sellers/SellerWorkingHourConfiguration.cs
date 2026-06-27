using AutoParts.Core.Entities.Sellers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Sellers;

public class SellerWorkingHourConfiguration : IEntityTypeConfiguration<SellerWorkingHour>
{
    public void Configure(EntityTypeBuilder<SellerWorkingHour> builder)
    {
        builder.ToTable("SellerWorkingHours");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.SellerProfileId);
        builder.HasIndex(x => x.DayOfWeek);
        builder.HasIndex(x => x.IsClosed);

        builder.HasOne(x => x.SellerProfile)
            .WithMany(x => x.WorkingHours)
            .HasForeignKey(x => x.SellerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
