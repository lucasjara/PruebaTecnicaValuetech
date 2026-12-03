using System.ComponentModel.DataAnnotations;

namespace Regions.API.DTOs;

public sealed class UpdateDistrictRequest
{
    [RangeAttribute(1, int.MaxValue)]
    public int IdDistrict { get; set; }

    [RangeAttribute(0, double.MaxValue)]
    public decimal Superficie { get; set; }

    [RangeAttribute(0, int.MaxValue)]
    public int Poblacion { get; set; }

    [RangeAttribute(0, double.MaxValue)]
    public decimal Densidad { get; set; }
}
