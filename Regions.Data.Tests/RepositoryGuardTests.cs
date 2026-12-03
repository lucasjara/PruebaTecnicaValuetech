using Microsoft.Extensions.Logging.Abstractions;
using Regions.Data.Database;
using Regions.Data.Repositories;
using Xunit;

namespace Regions.Data.Tests;

public sealed class RepositoryGuardTests
{
    private static RegionRepository CreateRegionRepository()
    {
        return new RegionRepository(
            new SqlConnectionFactory("Server=.;Database=Regions;Trusted_Connection=True;Connect Timeout=1"),
            NullLogger<RegionRepository>.Instance);
    }

    private static DistrictRepository CreateDistrictRepository()
    {
        return new DistrictRepository(
            new SqlConnectionFactory("Server=.;Database=Regions;Trusted_Connection=True;Connect Timeout=1"),
            NullLogger<DistrictRepository>.Instance);
    }

    [Fact]
    public async Task RegionRepository_GetById_Throws_ForInvalidId()
    {
        var repository = CreateRegionRepository();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetByIdAsync(0));
    }

    [Fact]
    public async Task DistrictRepository_GetByRegionId_Throws_ForInvalidId()
    {
        var repository = CreateDistrictRepository();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetByRegionIdAsync(0));
    }

    [Fact]
    public async Task DistrictRepository_Update_Throws_ForEmptyInformation()
    {
        var repository = CreateDistrictRepository();

        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.UpdateAdditionalInformationAsync(1, 1, string.Empty));
    }

    [Fact]
    public async Task DistrictRepository_Update_Throws_ForMalformedXml()
    {
        var repository = CreateDistrictRepository();

        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.UpdateAdditionalInformationAsync(1, 1, "<Info><Superficie>"));
    }
}