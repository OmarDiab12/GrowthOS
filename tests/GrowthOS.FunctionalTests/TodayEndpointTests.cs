using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace GrowthOS.FunctionalTests;

public sealed class TodayEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TodayEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetToday_ReturnsFoundationStatus()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/today");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<TodayStatusResponse>();
        Assert.Equal("GrowthOS is running.", payload?.Message);
    }

    private sealed record TodayStatusResponse(string Message);
}
