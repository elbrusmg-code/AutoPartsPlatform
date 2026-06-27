namespace AutoParts.Business.Features.Sellers.Dtos;

public class UpdateSellerWorkingHoursRequest
{
    public int UserId { get; set; }
    public int SellerProfileId { get; set; }

    public List<SellerWorkingHourInputDto> WorkingHours { get; set; } = new();
}
