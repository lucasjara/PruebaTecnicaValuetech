namespace Regions.MVC.Models;

public sealed class CommuneViewModel
{
    public int CommuneId { get; set; }

    public int RegionId { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal? Superficie { get; set; }

    public int? Poblacion { get; set; }

    public decimal? Densidad { get; set; }
}