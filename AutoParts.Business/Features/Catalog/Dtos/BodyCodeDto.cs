namespace AutoParts.Business.Features.Catalog.Dtos;

public class BodyCodeDto
{
    public int Id { get; set; }
    public int CarModelId { get; set; }
    public int? CarGenerationId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string? BodyTypeName { get; set; }
    public Dictionary<string, string> NameTranslations { get; set; } = new();
}
