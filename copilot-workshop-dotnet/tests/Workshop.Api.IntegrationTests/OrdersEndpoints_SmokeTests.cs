using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Workshop.Api.Contracts;
using Xunit;

namespace Workshop.Api.IntegrationTests;

public class OrdersEndpoints_SmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public OrdersEndpoints_SmokeTests(WebApplicationFactory<Program> factory)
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

    [Fact]
    public async Task GetById_NonExistent_Returns404()
    {
        using var client = _factory.CreateClient();
        var res = await client.GetAsync($"/api/orders/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, res.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidRequest_Returns400()
    {
        using var client = _factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/orders", new CreateOrderRequest
        {
            Email = "invalid-email",
            Items = new List<CreateOrderItemRequest>()
        });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Create_And_Get_Works()
    {
        using var client = _factory.CreateClient();
        
        // 1. Create
        var createRes = await client.PostAsJsonAsync("/api/orders", new CreateOrderRequest
        {
            Email = "integration@test.com",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "INT-TEST", Qty = 1, Price = 10.50m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
        var createdOrder = await createRes.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(createdOrder);

        // 2. Get
        var getRes = await client.GetAsync($"/api/orders/{createdOrder.Id}");
        Assert.Equal(HttpStatusCode.OK, getRes.StatusCode);
        var fetchedOrder = await getRes.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.Equal(createdOrder.Id, fetchedOrder.Id);
        Assert.NotNull(fetchedOrder.Items);
        Assert.Single(fetchedOrder.Items);
    }
}
