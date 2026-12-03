using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Regions.MVC.Models;
using Regions.MVC.Services;

namespace Regions.MVC.Controllers;

[Route("Regions")]
public sealed class RegionsController : Controller
{
    private readonly IRegionsApiClient _apiClient;
    private readonly ILogger<RegionsController> _logger;

    public RegionsController(IRegionsApiClient apiClient, ILogger<RegionsController> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var regions = await _apiClient.GetRegionsAsync(cancellationToken);

        return View(regions);
    }

    [HttpGet("{regionId:int}")]
    public async Task<IActionResult> Districts(int regionId, CancellationToken cancellationToken)
    {
        var Districts = await _apiClient.GetDistrictsAsync(regionId, cancellationToken);

        ViewData["RegionId"] = regionId;

        return View(Districts);
    }

    [HttpGet("{regionId:int}/Districts/{DistrictId:int}")]
    public async Task<IActionResult> Edit(int regionId, int DistrictId, CancellationToken cancellationToken)
    {
        var District = await _apiClient.GetDistrictAsync(regionId, DistrictId, cancellationToken);

        if (District is null)
        {
            _logger.LogWarning("District {DistrictId} was not found in region {RegionId}.", DistrictId, regionId);
            return NotFound();
        }

        var model = new EditDistrictViewModel
        {
            RegionId = regionId,
            DistrictId = DistrictId,
            Name = District.Name,
            Superficie = District.Superficie ?? 0,
            Poblacion = District.Poblacion ?? 0,
            Densidad = District.Densidad ?? 0
        };

        return View(model);
    }

    [HttpPost("{regionId:int}/Districts/{DistrictId:int}")]
    public async Task<IActionResult> Edit(
        [FromForm] int regionId,
        [FromForm] int DistrictId,
        [FromForm] string? superficie,
        [FromForm] int poblacion,
        [FromForm] string? densidad,
        CancellationToken cancellationToken)
    {
        var model = new EditDistrictViewModel
        {
            RegionId = regionId,
            DistrictId = DistrictId,
            Superficie = ParseDecimal(superficie),
            Poblacion = poblacion,
            Densidad = ParseDecimal(densidad)
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _apiClient.UpdateDistrictAsync(model.RegionId, model, cancellationToken);

        if (!updated)
        {
            _logger.LogWarning("District {DistrictId} was not updated in region {RegionId}.", model.DistrictId, model.RegionId);
            return NotFound();
        }

        _logger.LogInformation("District {DistrictId} was updated in region {RegionId}.", model.DistrictId, model.RegionId);

        TempData["Success"] = "Información actualizada correctamente.";

        return RedirectToAction(nameof(Districts), new { regionId = model.RegionId });
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0;
        }

        var normalized = value.Trim().Replace(',', '.');

        if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }

        return 0;
    }
}