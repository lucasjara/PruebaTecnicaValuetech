using System.Net;
using System.Net.Http.Json;
using Regions.MVC.Models;
using Regions.MVC.Services;
using Xunit;

namespace Regions.MVC.Tests;

public sealed class RegionsApiClientTests
{
    private static (RegionsApiClient Client, FakeHandler Handler) CreateClient(FakeHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("http://localhost") };
        return (new RegionsApiClient(httpClient), handler);
    }

    [Fact]
    public async Task GetRegionsAsync_DeserializesRegions()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, new[] { new RegionViewModel { RegionId = 1, Name = "Arica" } });
        var (client, _) = CreateClient(handler);

        var result = await client.GetRegionsAsync();

        Assert.Single(result);
        Assert.Equal("Arica", result[0].Name);
    }

    [Fact]
    public async Task GetDistrictsAsync_DeserializesDistricts()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, new[]
        {
            new DistrictViewModel { DistrictId = 15101, RegionId = 1, Name = "Arica" }
        });
        var (client, _) = CreateClient(handler);

        var result = await client.GetDistrictsAsync(1);

        Assert.Single(result);
        Assert.Equal(15101, result[0].DistrictId);
    }

    [Fact]
    public async Task GetDistrictAsync_ReturnsNull_ForNotFound()
    {
        var handler = new FakeHandler(HttpStatusCode.NotFound, null);
        var (client, _) = CreateClient(handler);

        var result = await client.GetDistrictAsync(1, 999);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateDistrictAsync_PostsCamelCasePayload()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, null);
        var (client, _) = CreateClient(handler);

        var updated = await client.UpdateDistrictAsync(1, new EditDistrictViewModel
        {
            RegionId = 1,
            DistrictId = 15101,
            Superficie = 4799.4m,
            Poblacion = 241653,
            Densidad = 51.6m
        });

        Assert.True(updated);
        Assert.NotNull(handler.CapturedBody);
        Assert.Contains("idDistrict", handler.CapturedBody!);
        Assert.Contains("superficie", handler.CapturedBody!);
    }

    [Fact]
    public async Task UpdateDistrictAsync_ReturnsFalse_ForNotFound()
    {
        var handler = new FakeHandler(HttpStatusCode.NotFound, null);
        var (client, _) = CreateClient(handler);

        var updated = await client.UpdateDistrictAsync(1, new EditDistrictViewModel { DistrictId = 999 });

        Assert.False(updated);
    }

    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode _statusCode;
        private readonly object? _payload;

        public string? CapturedBody { get; private set; }

        public FakeHandler(HttpStatusCode statusCode, object? payload)
        {
            _statusCode = statusCode;
            _payload = payload;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Content is not null)
            {
                CapturedBody = await request.Content.ReadAsStringAsync(cancellationToken);
            }

            var response = new HttpResponseMessage(_statusCode);

            if (_payload is not null)
            {
                response.Content = JsonContent.Create(_payload);
            }

            return response;
        }
    }
}