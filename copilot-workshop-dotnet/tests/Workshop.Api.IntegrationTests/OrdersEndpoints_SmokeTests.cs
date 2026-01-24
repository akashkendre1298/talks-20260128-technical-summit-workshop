using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Workshop.Api.IntegrationTests;

// Intentionally thin: in the workshop you will let Copilot extend this with real tests.
public class OrdersEndpoints_SmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OrdersEndpoints_SmokeTests(
        WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_Returns200()
    {
        using var client = _factory.CreateClient();
        var res = await client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
    }
}
