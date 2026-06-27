namespace AutoParts.Business.Features.Listings.Dtos;

public class FavoriteStatusDto
{
    public int ListingId { get; set; }
    public int UserId { get; set; }
    public bool IsFavorite { get; set; }
}
