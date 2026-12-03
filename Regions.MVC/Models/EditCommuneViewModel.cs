using System.ComponentModel.DataAnnotations;

namespace Regions.MVC.Models;

public sealed class EditCommuneViewModel
{
    public int RegionId { get; set; }

    public int CommuneId { get; set; }

    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Superficie { get; set; }

    [Range(0, int.MaxValue)]
    public int Poblacion { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Densidad { get; set; }
}