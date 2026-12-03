namespace Regions.MVC.Models;

public sealed class DistrictViewModel
{
    public int DistrictId { get; set; }

    public int RegionId { get; set; }

    public string Name { get; set; } = string.Empty;

    public AdditionalInformationViewModel? AdditionalInformation { get; set; }

    public decimal? Superficie => AdditionalInformation?.Superficie;

    public int? Poblacion => AdditionalInformation?.Poblacion;

    public decimal? Densidad => AdditionalInformation?.Densidad;
}