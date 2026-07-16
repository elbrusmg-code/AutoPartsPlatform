using AutoParts.Core.Entities.Promotions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Promotions;

public class PromotionWorkerRunConfiguration : IEntityTypeConfiguration<PromotionWorkerRun>
{
    public void Configure(EntityTypeBuilder<PromotionWorkerRun> b)
    {
        b.ToTable("PromotionWorkerRuns");
        b.HasKey(x => x.Id);
        b.Property(x => x.WorkerType).HasMaxLength(30).IsRequired();
        b.Property(x => x.HostName).HasMaxLength(200);
        b.Property(x => x.ErrorSummary).HasMaxLength(2000);
        b.HasIndex(x => new { x.WorkerType, x.StartedAt });
    }
}
