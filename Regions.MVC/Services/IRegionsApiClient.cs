using System.Net.Http.Json;
using Regions.MVC.Models;

namespace Regions.MVC.Services;

public interface IRegionsApiClient
{
    Task<IReadOnlyList<RegionViewModel>> GetRegionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DistrictViewModel>> GetDistrictsAsync(int regionId, CancellationToken cancellationToken = default);

    Task<DistrictViewModel?> GetDistrictAsync(int regionId, int DistrictId, CancellationToken cancellationToken = default);

    Task<bool> UpdateDistrictAsync(int regionId, EditDistrictViewModel request, CancellationToken cancellationToken = default);
}