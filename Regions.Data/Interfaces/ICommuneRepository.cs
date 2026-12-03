using Regions.Data.Models;

namespace Regions.Data.Interfaces;

public interface ICommuneRepository
{
    Task<IReadOnlyList<Commune>> GetByRegionIdAsync(int regionId);

    Task<Commune?> GetByIdAsync(int regionId, int communeId);

    Task<bool> UpdateAdditionalInformationAsync(int regionId, int communeId, string additionalInformation);
}