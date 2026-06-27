namespace AutoParts.Business.Features.Localization.Dtos;

public class StaticContentTranslationDto
{
    public int Id { get; set; }
    public int StaticContentId { get; set; }
    public int LanguageId { get; set; }
    public string? LanguageCode { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
}
