using Microsoft.Extensions.Logging.Abstractions;
using Regions.Data.Database;
using Regions.Data.Repositories;
using Xunit;

namespace Regions.Data.Tests;

public sealed class IntegrationTests
{
    private static readonly string? ConnectionString = Environment.GetEnvironmentVariable("REGIONS_TEST_CONNECTION");

    private static SqlConnectionFactory CreateFactory()
    {
        return new SqlConnectionFactory(ConnectionString!);
    }

    [Fact]
    public async Task GetAllRegions_ReturnsSeededData()
    {
        if (ConnectionString is null)
        {
            return;
        }

        var repository = new RegionRepository(CreateFactory(), NullLogger<RegionRepository>.Instance);

        var regions = await repository.GetAllAsync();

        Assert.Equal(16, regions.Count);
    }

    [Fact]
    public async Task GetDistrictById_ReturnsAdditionalInformation()
    {
        if (ConnectionString is null)
        {
            return;
        }

        var repository = new DistrictRepository(CreateFactory(), NullLogger<DistrictRepository>.Instance);

        var District = await repository.GetByIdAsync(1, 15101);

        Assert.NotNull(District);
        Assert.Equal("Arica", District!.Name);
        Assert.Contains("<Superficie>", District.AdditionalInformation);
    }

    [Fact]
    public async Task UpdateAdditionalInformation_PersistsXml()
    {
        if (ConnectionString is null)
        {
            return;
        }

        var repository = new DistrictRepository(CreateFactory(), NullLogger<DistrictRepository>.Instance);
        var xml = "<Info><Superficie>1.1</Superficie><Poblacion Densidad=\"2.2\">3</Poblacion></Info>";

        var updated = await repository.UpdateAdditionalInformationAsync(1, 15101, xml);

        Assert.True(updated);

        var District = await repository.GetByIdAsync(1, 15101);

        Assert.Equal(xml, District!.AdditionalInformation);
    }
}