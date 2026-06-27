using AutoParts.Core.Entities.Admin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Admin;

public class BlockedKeywordConfiguration : IEntityTypeConfiguration<BlockedKeyword>
{
    public void Configure(EntityTypeBuilder<BlockedKeyword> builder)
    {
        builder.ToTable("BlockedKeywords");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Keyword)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.NormalizedKeyword)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ScopeCode)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(x => x.Reason)
            .HasMaxLength(1000);

        builder.HasIndex(x => x.NormalizedKeyword)
            .IsUnique();

        builder.HasIndex(x => x.ScopeCode);
        builder.HasIndex(x => x.IsActive);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
