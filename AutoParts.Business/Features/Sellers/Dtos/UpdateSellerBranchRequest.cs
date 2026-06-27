namespace AutoParts.Business.Features.Sellers.Dtos;

public class UpdateSellerBranchRequest
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;
    public int? CityId { get; set; }

    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }

    public bool IsMain { get; set; }
}
