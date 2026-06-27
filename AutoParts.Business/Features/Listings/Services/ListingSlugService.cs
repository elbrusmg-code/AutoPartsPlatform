using System.Text.RegularExpressions;
using AutoParts.Data.Repositories.Interfaces;

namespace AutoParts.Business.Features.Listings.Services;

public class ListingSlugService
{
    private readonly IListingRepository _listingRepository;

    public ListingSlugService(IListingRepository listingRepository)
    {
        _listingRepository = listingRepository;
    }

    public async Task<string> GenerateUniqueSlugAsync(
        string? source,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var baseSlug = Normalize(source);
        var slug = baseSlug;
        var suffix = 2;

        while (await _listingRepository.SlugExistsAsync(slug, excludeId, cancellationToken))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return slug;
    }

    private static string Normalize(string? source)
    {
        var value = string.IsNullOrWhiteSpace(source)
            ? "elan"
            : source.Trim().ToLowerInvariant();

        value = value
            .Replace('ə', 'e')
            .Replace('ı', 'i')
            .Replace('ö', 'o')
            .Replace('ü', 'u')
            .Replace('ş', 's')
            .Replace('ç', 'c')
            .Replace('ğ', 'g');

        value = Regex.Replace(value, @"\s+", "-");
        value = Regex.Replace(value, @"[^a-z0-9-]", string.Empty);
        value = Regex.Replace(value, "-{2,}", "-").Trim('-');

        return string.IsNullOrWhiteSpace(value) ? "elan" : value;
    }
}
