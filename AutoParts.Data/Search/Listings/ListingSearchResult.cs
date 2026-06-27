using AutoParts.Core.Entities.Listings;

namespace AutoParts.Data.Search.Listings;

public class ListingSearchResult
{
    public List<Listing> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
