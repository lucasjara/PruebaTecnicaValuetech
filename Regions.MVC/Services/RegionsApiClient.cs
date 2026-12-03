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

    public async Task<IReadOnlyList<DistrictViewModel>> GetDistrictsAsync(int regionId, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<IReadOnlyList<DistrictViewModel>>($"api/regions/{regionId}/Districts", cancellationToken)
            ?? Array.Empty<DistrictViewModel>();
    }

    public async Task<DistrictViewModel?> GetDistrictAsync(int regionId, int DistrictId, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync($"api/regions/{regionId}/Districts/{DistrictId}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<DistrictViewModel>(cancellationToken);
    }

    public async Task<bool> UpdateDistrictAsync(int regionId, EditDistrictViewModel request, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            IdDistrict = request.DistrictId,
            superficie = request.Superficie,
            poblacion = request.Poblacion,
            densidad = request.Densidad
        };

        var response = await _httpClient.PostAsJsonAsync($"api/regions/{regionId}/Districts", payload, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();

        return true;
    }
}