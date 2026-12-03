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

    private static CommuneRepository CreateCommuneRepository()
    {
        return new CommuneRepository(
            new SqlConnectionFactory("Server=.;Database=Regions;Trusted_Connection=True;Connect Timeout=1"),
            NullLogger<CommuneRepository>.Instance);
    }

    [Fact]
    public async Task RegionRepository_GetById_Throws_ForInvalidId()
    {
        var repository = CreateRegionRepository();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetByIdAsync(0));
    }

    [Fact]
    public async Task CommuneRepository_GetByRegionId_Throws_ForInvalidId()
    {
        var repository = CreateCommuneRepository();

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => repository.GetByRegionIdAsync(0));
    }

    [Fact]
    public async Task CommuneRepository_Update_Throws_ForEmptyInformation()
    {
        var repository = CreateCommuneRepository();

        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.UpdateAdditionalInformationAsync(1, 1, string.Empty));
    }

    [Fact]
    public async Task CommuneRepository_Update_Throws_ForMalformedXml()
    {
        var repository = CreateCommuneRepository();

        await Assert.ThrowsAsync<ArgumentException>(
            () => repository.UpdateAdditionalInformationAsync(1, 1, "<Info><Superficie>"));
    }
}