using AutoParts.Core.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Identity;

public class UserLoginProviderConfiguration : IEntityTypeConfiguration<UserLoginProvider>
{
    public void Configure(EntityTypeBuilder<UserLoginProvider> builder)
    {
        builder.ToTable("UserLoginProviders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProviderUserId)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.ProviderName)
            .HasMaxLength(100);

        builder.HasIndex(x => x.AppUserId);
        builder.HasIndex(x => x.ProviderType);
        builder.HasIndex(x => new { x.ProviderType, x.ProviderUserId })
            .IsUnique();
        builder.HasIndex(x => x.IsActive);

        builder.HasOne(x => x.AppUser)
            .WithMany(x => x.LoginProviders)
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
