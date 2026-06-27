namespace AutoParts.Business.Features.Localization.Dtos;

public class SaveStaticContentTranslationRequest
{
    public int StaticContentId { get; set; }
    public int LanguageId { get; set; }
    public string? Title { get; set; }
    public string? Body { get; set; }
}
