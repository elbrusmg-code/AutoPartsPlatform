using AutoParts.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Identity;

public class UserOtpCodeConfiguration : IEntityTypeConfiguration<UserOtpCode>
{
    public void Configure(EntityTypeBuilder<UserOtpCode> builder)
    {
        builder.ToTable("UserOtpCodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .HasMaxLength(150);

        builder.Property(x => x.CodeHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.IpAddress)
            .HasMaxLength(100);

        builder.Ignore(x => x.IsUsed);
        builder.Ignore(x => x.IsExpired);
        builder.Ignore(x => x.IsActive);

        builder.HasIndex(x => x.AppUserId);
        builder.HasIndex(x => x.PhoneNumber);
        builder.HasIndex(x => x.Email);
        builder.HasIndex(x => x.ProviderType);
        builder.HasIndex(x => x.ExpiresAt);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.UsedAt);
        builder.HasIndex(x => x.AttemptCount);

        builder.HasOne(x => x.AppUser)
            .WithMany(x => x.OtpCodes)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
