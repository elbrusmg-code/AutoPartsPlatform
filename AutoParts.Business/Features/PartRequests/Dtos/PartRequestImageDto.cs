namespace AutoParts.Business.Features.PartRequests.Dtos;

public class PartRequestImageDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
}
