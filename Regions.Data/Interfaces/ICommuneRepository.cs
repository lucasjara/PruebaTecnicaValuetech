using Regions.Data.Models;

namespace Regions.Data.Interfaces;

public interface ICommuneRepository
{
    Task<IReadOnlyList<Commune>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default);

    Task<Commune?> GetByIdAsync(int regionId, int communeId, CancellationToken cancellationToken = default);

    Task<bool> UpdateAdditionalInformationAsync(int regionId, int communeId, string additionalInformation, CancellationToken cancellationToken = default);
}