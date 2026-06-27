using AutoParts.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Identity;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TokenHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.CreatedByIp)
            .HasMaxLength(100);

        builder.Property(x => x.RevokedByIp)
            .HasMaxLength(100);

        builder.Property(x => x.ReplacedByTokenHash)
            .HasMaxLength(500);

        builder.Ignore(x => x.IsRevoked);
        builder.Ignore(x => x.IsExpired);
        builder.Ignore(x => x.IsActive);

        builder.HasIndex(x => x.AppUserId);
        builder.HasIndex(x => x.TokenHash)
            .IsUnique();
        builder.HasIndex(x => x.ExpiresAt);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.RevokedAt);

        builder.HasOne(x => x.AppUser)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
