namespace AutoParts.Business.Features.Catalog.Dtos;

public class SellerProfileTypeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
