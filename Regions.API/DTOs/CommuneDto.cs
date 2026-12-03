namespace Regions.API.DTOs;

public sealed class CommuneDto
{
    public int CommuneId { get; set; }

    public int RegionId { get; set; }

    public string Name { get; set; } = string.Empty;

    public AdditionalInformationDto? AdditionalInformation { get; set; }
}