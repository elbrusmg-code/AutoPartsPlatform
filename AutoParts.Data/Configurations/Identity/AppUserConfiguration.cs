using AutoParts.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Identity;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("AppUsers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
            .HasMaxLength(150);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.NormalizedEmail)
            .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.NormalizedPhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.PasswordHash)
            .HasMaxLength(500);

        builder.Property(x => x.PasswordSalt)
            .HasMaxLength(500);

        builder.Property(x => x.AvatarUrl)
            .HasMaxLength(700);

        builder.Property(x => x.BanReason)
            .HasMaxLength(1000);

        builder.Property(x => x.LastLoginIpAddress)
            .HasMaxLength(100);

        builder.HasIndex(x => x.NormalizedEmail)
            .IsUnique();

        builder.HasIndex(x => x.NormalizedPhoneNumber)
            .IsUnique();

        builder.HasIndex(x => x.IsEmailVerified);
        builder.HasIndex(x => x.IsPhoneVerified);
        builder.HasIndex(x => x.Role);
        builder.HasIndex(x => x.AuthProviderType);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => x.IsBanned);
        builder.HasIndex(x => x.BannedAt);
        builder.HasIndex(x => x.BannedByUserId);
        builder.HasIndex(x => x.LastLoginAt);

        builder.HasMany(x => x.RefreshTokens)
            .WithOne(x => x.AppUser)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.LoginProviders)
            .WithOne(x => x.AppUser)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.OtpCodes)
            .WithOne(x => x.AppUser)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
