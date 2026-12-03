using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Regions.API.DTOs;
using Regions.API.Validators;
using Regions.Data.Interfaces;
using Regions.Data.Models;

namespace Regions.API.Controllers;

[ApiController]
[Route("api/regions")]
public sealed class RegionsController : ControllerBase
{
    private readonly IRegionRepository _regionRepository;
    private readonly IDistrictRepository _DistrictRepository;
    private readonly ILogger<RegionsController> _logger;

    public RegionsController(
        IRegionRepository regionRepository,
        IDistrictRepository DistrictRepository,
        ILogger<RegionsController> logger)
    {
        _regionRepository = regionRepository;
        _DistrictRepository = DistrictRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RegionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var regions = await _regionRepository.GetAllAsync(cancellationToken);

        return Ok(regions.Select(Map).ToList());
    }

    [HttpGet("{regionId:int}")]
    public async Task<ActionResult<RegionDto>> GetById(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        CancellationToken cancellationToken)
    {
        var region = await _regionRepository.GetByIdAsync(regionId, cancellationToken);

        if (region is null)
        {
            _logger.LogWarning("Region {RegionId} was not found.", regionId);
            return NotFound();
        }

        return Ok(Map(region));
    }

    [HttpGet("{regionId:int}/Districts")]
    public async Task<ActionResult<IReadOnlyList<DistrictDto>>> GetDistricts(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        CancellationToken cancellationToken)
    {
        var region = await _regionRepository.GetByIdAsync(regionId, cancellationToken);

        if (region is null)
        {
            _logger.LogWarning("Region {RegionId} was not found.", regionId);
            return NotFound();
        }

        var Districts = await _DistrictRepository.GetByRegionIdAsync(regionId, cancellationToken);

        return Ok(Districts.Select(Map).ToList());
    }

    [HttpGet("{regionId:int}/Districts/{DistrictId:int}")]
    public async Task<ActionResult<DistrictDto>> GetDistrict(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        [RangeAttribute(1, int.MaxValue)] int DistrictId,
        CancellationToken cancellationToken)
    {
        var District = await _DistrictRepository.GetByIdAsync(regionId, DistrictId, cancellationToken);

        if (District is null)
        {
            _logger.LogWarning("District {DistrictId} was not found in region {RegionId}.", DistrictId, regionId);
            return NotFound();
        }

        return Ok(Map(District));
    }

    [HttpPost("{regionId:int}/Districts")]
    public async Task<ActionResult> UpdateDistrict(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        [FromBody] UpdateDistrictRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var information = new AdditionalInformationDto
        {
            Superficie = request.Superficie,
            Poblacion = request.Poblacion,
            Densidad = request.Densidad
        };

        var xml = XmlAdditionalInformation.ToXml(information);

        var updated = await _DistrictRepository.UpdateAdditionalInformationAsync(
            regionId,
            request.IdDistrict,
            xml,
            cancellationToken);

        if (!updated)
        {
            _logger.LogWarning("District {DistrictId} was not updated in region {RegionId}.", request.IdDistrict, regionId);
            return NotFound();
        }

        _logger.LogInformation("District {DistrictId} was updated in region {RegionId}.", request.IdDistrict, regionId);

        return Ok();
    }

    private static RegionDto Map(Region region)
    {
        return new RegionDto
        {
            RegionId = region.RegionId,
            Name = region.Name
        };
    }

    private static DistrictDto Map(District District)
    {
        return new DistrictDto
        {
            DistrictId = District.DistrictId,
            RegionId = District.RegionId,
            Name = District.Name,
            AdditionalInformation = XmlAdditionalInformation.FromXml(District.AdditionalInformation)
        };
    }
}
