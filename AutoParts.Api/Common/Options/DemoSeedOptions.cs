namespace AutoParts.Api.Common.Options;

public class DemoSeedOptions
{
    public bool Enabled { get; set; }
    public bool IncludeUsers { get; set; } = true;
    public bool IncludeListings { get; set; } = true;
    public bool IncludePartRequests { get; set; } = true;
    public bool IncludePayments { get; set; } = true;
    public bool IncludeReports { get; set; } = true;
}
