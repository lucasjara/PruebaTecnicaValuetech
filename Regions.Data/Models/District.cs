namespace Regions.Data.Models;

public sealed class District
{
    public int DistrictId { get; set; }
    public int RegionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AdditionalInformation { get; set; }
}