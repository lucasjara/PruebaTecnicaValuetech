using Regions.Data.Models;

namespace Regions.Data.Interfaces;

public interface IRegionRepository
{
    Task<IReadOnlyList<Region>> GetAllAsync();

    Task<Region?> GetByIdAsync(int regionId);
}