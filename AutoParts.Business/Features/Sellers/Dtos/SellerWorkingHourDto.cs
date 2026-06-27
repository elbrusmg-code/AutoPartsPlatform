namespace AutoParts.Business.Features.Sellers.Dtos;

public class SellerWorkingHourDto
{
    public int Id { get; set; }
    public int SellerProfileId { get; set; }
    public int DayOfWeek { get; set; }
    public TimeSpan? OpenTime { get; set; }
    public TimeSpan? CloseTime { get; set; }
    public bool IsClosed { get; set; }
}
