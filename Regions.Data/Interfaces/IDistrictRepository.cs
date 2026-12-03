using Regions.Data.Models;

namespace Regions.Data.Interfaces;

public interface IDistrictRepository
{
    Task<IReadOnlyList<District>> GetByRegionIdAsync(int regionId, CancellationToken cancellationToken = default);

    Task<District?> GetByIdAsync(int regionId, int DistrictId, CancellationToken cancellationToken = default);

    Task<bool> UpdateAdditionalInformationAsync(int regionId, int DistrictId, string additionalInformation, CancellationToken cancellationToken = default);
}