using System.Text.RegularExpressions;
using AutoParts.Data.Repositories.Interfaces;

namespace AutoParts.Business.Features.Sellers.Services;

public class SellerSlugService
{
    private readonly ISellerRepository _sellerRepository;

    public SellerSlugService(ISellerRepository sellerRepository)
    {
        _sellerRepository = sellerRepository;
    }

    public async Task<string> GenerateUniqueSlugAsync(
        string? source,
        int? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var baseSlug = Normalize(source);
        var slug = baseSlug;
        var suffix = 2;

        while (await _sellerRepository.SlugExistsAsync(slug, excludeId, cancellationToken))
        {
            slug = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return slug;
    }

    private static string Normalize(string? source)
    {
        var value = string.IsNullOrWhiteSpace(source)
            ? "satici"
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

        return string.IsNullOrWhiteSpace(value) ? "satici" : value;
    }
}
