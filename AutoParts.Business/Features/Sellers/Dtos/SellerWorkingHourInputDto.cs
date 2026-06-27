namespace AutoParts.Business.Features.Sellers.Dtos;

public class SellerWorkingHourInputDto
{
    public int DayOfWeek { get; set; }
    public TimeSpan? OpensAt { get; set; }
    public TimeSpan? ClosesAt { get; set; }
    public bool IsClosed { get; set; }
}
