namespace AutoParts.Business.Features.Monetization.Dtos;

public class AdPlacementDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Platform { get; set; }
    public bool IsActive { get; set; }
}
