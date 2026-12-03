using Regions.Data.Models;

namespace Regions.Data.Interfaces;

public interface IRegionRepository
{
    Task<IReadOnlyList<Region>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Region?> GetByIdAsync(int regionId, CancellationToken cancellationToken = default);
}