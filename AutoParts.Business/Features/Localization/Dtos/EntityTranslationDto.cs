namespace AutoParts.Business.Features.Localization.Dtos;

public class EntityTranslationDto
{
    public int Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public int LanguageId { get; set; }
    public string? LanguageCode { get; set; }
    public string Value { get; set; } = string.Empty;
}
