using System.Net.Http.Json;
using Regions.MVC.Models;

namespace Regions.MVC.Services;

public interface IRegionsApiClient
{
    Task<IReadOnlyList<RegionViewModel>> GetRegionsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CommuneViewModel>> GetCommunesAsync(int regionId, CancellationToken cancellationToken = default);

    Task<CommuneViewModel?> GetCommuneAsync(int regionId, int communeId, CancellationToken cancellationToken = default);

    Task<bool> UpdateCommuneAsync(int regionId, EditCommuneViewModel request, CancellationToken cancellationToken = default);
}