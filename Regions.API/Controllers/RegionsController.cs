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
    private readonly ICommuneRepository _communeRepository;
    private readonly ILogger<RegionsController> _logger;

    public RegionsController(
        IRegionRepository regionRepository,
        ICommuneRepository communeRepository,
        ILogger<RegionsController> logger)
    {
        _regionRepository = regionRepository;
        _communeRepository = communeRepository;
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

    [HttpGet("{regionId:int}/communes")]
    public async Task<ActionResult<IReadOnlyList<CommuneDto>>> GetCommunes(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        CancellationToken cancellationToken)
    {
        var region = await _regionRepository.GetByIdAsync(regionId, cancellationToken);

        if (region is null)
        {
            _logger.LogWarning("Region {RegionId} was not found.", regionId);
            return NotFound();
        }

        var communes = await _communeRepository.GetByRegionIdAsync(regionId, cancellationToken);

        return Ok(communes.Select(Map).ToList());
    }

    [HttpGet("{regionId:int}/communes/{communeId:int}")]
    public async Task<ActionResult<CommuneDto>> GetCommune(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        [RangeAttribute(1, int.MaxValue)] int communeId,
        CancellationToken cancellationToken)
    {
        var commune = await _communeRepository.GetByIdAsync(regionId, communeId, cancellationToken);

        if (commune is null)
        {
            _logger.LogWarning("Commune {CommuneId} was not found in region {RegionId}.", communeId, regionId);
            return NotFound();
        }

        return Ok(Map(commune));
    }

    [HttpPost("{regionId:int}/communes")]
    public async Task<ActionResult> UpdateCommune(
        [RangeAttribute(1, int.MaxValue)] int regionId,
        [FromBody] UpdateCommuneRequest request,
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

        var updated = await _communeRepository.UpdateAdditionalInformationAsync(
            regionId,
            request.IdComuna,
            xml,
            cancellationToken);

        if (!updated)
        {
            _logger.LogWarning("Commune {CommuneId} was not updated in region {RegionId}.", request.IdComuna, regionId);
            return NotFound();
        }

        _logger.LogInformation("Commune {CommuneId} was updated in region {RegionId}.", request.IdComuna, regionId);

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

    private static CommuneDto Map(Commune commune)
    {
        return new CommuneDto
        {
            CommuneId = commune.CommuneId,
            RegionId = commune.RegionId,
            Name = commune.Name,
            AdditionalInformation = XmlAdditionalInformation.FromXml(commune.AdditionalInformation)
        };
    }
}
