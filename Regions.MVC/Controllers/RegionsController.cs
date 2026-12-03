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
    public async Task<IActionResult> Communes(int regionId, CancellationToken cancellationToken)
    {
        var communes = await _apiClient.GetCommunesAsync(regionId, cancellationToken);

        ViewData["RegionId"] = regionId;

        return View(communes);
    }

    [HttpGet("{regionId:int}/communes/{communeId:int}")]
    public async Task<IActionResult> Edit(int regionId, int communeId, CancellationToken cancellationToken)
    {
        var commune = await _apiClient.GetCommuneAsync(regionId, communeId, cancellationToken);

        if (commune is null)
        {
            _logger.LogWarning("Commune {CommuneId} was not found in region {RegionId}.", communeId, regionId);
            return NotFound();
        }

        var model = new EditCommuneViewModel
        {
            RegionId = regionId,
            CommuneId = communeId,
            Name = commune.Name,
            Superficie = commune.Superficie ?? 0,
            Poblacion = commune.Poblacion ?? 0,
            Densidad = commune.Densidad ?? 0
        };

        return View(model);
    }

    [HttpPost("{regionId:int}/communes/{communeId:int}")]
    public async Task<IActionResult> Edit(
        [FromForm] int regionId,
        [FromForm] int communeId,
        [FromForm] string? superficie,
        [FromForm] int poblacion,
        [FromForm] string? densidad,
        CancellationToken cancellationToken)
    {
        var model = new EditCommuneViewModel
        {
            RegionId = regionId,
            CommuneId = communeId,
            Superficie = ParseDecimal(superficie),
            Poblacion = poblacion,
            Densidad = ParseDecimal(densidad)
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _apiClient.UpdateCommuneAsync(model.RegionId, model, cancellationToken);

        if (!updated)
        {
            _logger.LogWarning("Commune {CommuneId} was not updated in region {RegionId}.", model.CommuneId, model.RegionId);
            return NotFound();
        }

        _logger.LogInformation("Commune {CommuneId} was updated in region {RegionId}.", model.CommuneId, model.RegionId);

        TempData["Success"] = "Información actualizada correctamente.";

        return RedirectToAction(nameof(Communes), new { regionId = model.RegionId });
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