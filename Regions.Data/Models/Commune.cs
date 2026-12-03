namespace Regions.Data.Models;

public sealed class Commune
{
    public int CommuneId { get; set; }
    public int RegionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? AdditionalInformation { get; set; }
}