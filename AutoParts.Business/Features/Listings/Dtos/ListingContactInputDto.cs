namespace AutoParts.Business.Features.Listings.Dtos;

public class ListingContactInputDto
{
    public string? ContactName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? Email { get; set; }
    public bool ShowPhone { get; set; } = true;
    public bool ShowWhatsApp { get; set; } = true;
}
