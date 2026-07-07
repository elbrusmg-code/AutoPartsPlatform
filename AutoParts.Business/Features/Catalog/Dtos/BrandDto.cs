namespace AutoParts.Business.Features.Catalog.Dtos;

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string? LogoUrl { get; set; }
    public string? CountryName { get; set; }
    public int DisplayOrder { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
