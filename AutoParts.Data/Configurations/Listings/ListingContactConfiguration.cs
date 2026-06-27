using AutoParts.Core.Entities.Listings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoParts.Data.Configurations.Listings;

public class ListingContactConfiguration : IEntityTypeConfiguration<ListingContact>
{
    public void Configure(EntityTypeBuilder<ListingContact> builder)
    {
        builder.ToTable("ListingContacts");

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

        builder.HasIndex(x => x.ListingId)
            .IsUnique();

        builder.HasOne(x => x.Listing)
            .WithOne(x => x.Contact)
            .HasForeignKey<ListingContact>(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
