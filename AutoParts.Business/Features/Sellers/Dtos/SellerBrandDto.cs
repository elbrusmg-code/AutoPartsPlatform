namespace AutoParts.Business.Features.Sellers.Dtos;

public class SellerBrandDto
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public int BrandId { get; set; }
    public string? BrandName { get; set; }
}
