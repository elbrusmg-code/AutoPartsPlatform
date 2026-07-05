using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AutoParts.Business.Common;

public static class PublicIndividualSellerSlug
{
    private const string SigningKey = "AutoPartsPlatform:IndividualSellerPublicSlug:v1";

    public static string Create(int userId, string? displayName)
    {
        var name = Slugify(string.IsNullOrWhiteSpace(displayName) ? "seller" : displayName);
        var token = CreateToken(userId);
        return $"{name}-{token}";
    }

    public static bool Matches(string? slug, int userId, string? displayName)
    {
        return string.Equals(
            slug?.Trim(),
            Create(userId, displayName),
            StringComparison.OrdinalIgnoreCase);
    }

    private static string CreateToken(int userId)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SigningKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(userId.ToString(CultureInfo.InvariantCulture)));
        return Convert.ToHexString(hash).ToLowerInvariant()[..10];
    }

    private static string Slugify(string value)
    {
        var normalized = value.Trim().ToLowerInvariant()
            .Replace('ə', 'e')
            .Replace('ı', 'i')
            .Replace('ö', 'o')
            .Replace('ü', 'u')
            .Replace('ğ', 'g')
            .Replace('ş', 's')
            .Replace('ç', 'c');

        var builder = new StringBuilder(normalized.Length);
        var previousDash = false;

        foreach (var character in normalized.Normalize(NormalizationForm.FormD))
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(character))
            {
                builder.Append(character);
                previousDash = false;
                continue;
            }

            if (!previousDash)
            {
                builder.Append('-');
                previousDash = true;
            }
        }

        var slug = builder.ToString().Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? "seller" : slug;
    }
}
