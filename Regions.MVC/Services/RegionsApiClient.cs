using System.Net;
using System.Net.Http.Json;
using Regions.MVC.Models;

namespace Regions.MVC.Services;

public sealed class RegionsApiClient : IRegionsApiClient
{
    private readonly HttpClient _httpClient;

    public RegionsApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<RegionViewModel>> GetRegionsAsync(CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<RegionViewModel>>("api/regions", cancellationToken)
            ?? Array.Empty<RegionViewModel>();
    }

    public async Task<IReadOnlyList<CommuneViewModel>> GetCommunesAsync(int regionId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<CommuneViewModel>>($"api/regions/{regionId}/communes", cancellationToken)
            ?? Array.Empty<CommuneViewModel>();
    }

    public async Task<CommuneViewModel?> GetCommuneAsync(int regionId, int communeId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"api/regions/{regionId}/communes/{communeId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CommuneViewModel>(cancellationToken);
    }

    public async Task<bool> UpdateCommuneAsync(int regionId, EditCommuneViewModel request, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            idComuna = request.CommuneId,
            superficie = request.Superficie,
            poblacion = request.Poblacion,
            densidad = request.Densidad
        };

        var response = await _httpClient.PostAsJsonAsync($"api/regions/{regionId}/communes", payload, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();

        return true;
    }
}