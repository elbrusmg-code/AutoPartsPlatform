namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PublicPartRequestDetailDto : PublicPartRequestCardDto
{
    public int? BodyCodeId { get; set; }
    public string? BodyCode { get; set; }

    public int? EngineCodeId { get; set; }
    public string? EngineCode { get; set; }

    public string? ContactPreview { get; set; }
}
