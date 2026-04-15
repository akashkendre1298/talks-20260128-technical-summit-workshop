using Moq;
using Workshop.Api.Contracts;
using Workshop.Api.Domain;
using Workshop.Api.Repositories;
using Workshop.Api.Services;
using Xunit;

namespace Workshop.Api.UnitTests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock;
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        _service = new OrderService(_repositoryMock.Object);
    }

    [Fact]
    public void CreateOrder_CalculatesTotalCorrectly()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "SKU1", Qty = 2, Price = 10.0m },
                new CreateOrderItemRequest { Sku = "SKU2", Qty = 1, Price = 5.0m }
            }
        };

        // Act
        var result = _service.CreateOrder(request);

        // Assert
        Assert.Equal(25.0m, result.TotalAmount);
        _repositoryMock.Verify(r => r.Add(It.IsAny<Order>()), Times.Once);
    }

    [Fact]
    public void CreateOrder_AppliesDiscount_WhenCodeIsCorrect()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            DiscountCode = "COV10",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "SKU1", Qty = 1, Price = 100.0m }
            }
        };

        // Act
        var result = _service.CreateOrder(request);

        // Assert
        Assert.Equal(90.0m, result.TotalAmount);
        Assert.Equal(10.0m, result.DiscountAmount);
        Assert.Equal("COV10", result.AppliedDiscountCode);
        Assert.Single(result.Items);
        Assert.Equal("SKU1", result.Items[0].Sku);
    }

    [Fact]
    public void CreateOrder_EmptyItems_CalculatesZeroTotal()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            Items = new List<CreateOrderItemRequest>()
        };

        // Act
        var result = _service.CreateOrder(request);

        // Assert
        Assert.Equal(0m, result.TotalAmount);
    }

    [Fact]
    public void CreateOrder_NullEmail_SavesAsEmptyString()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            Email = null,
            Items = new List<CreateOrderItemRequest>()
        };

        // Act
        var result = _service.CreateOrder(request);

        // Assert
        Assert.Equal(string.Empty, result.CustomerEmail);
    }

    [Fact]
    public void GetOrders_FiltersByStatus_CaseInsensitive()
    {
        // Arrange
        var orders = new List<Order>
        {
            new Order { Status = OrderStatus.Paid },
            new Order { Status = OrderStatus.Created }
        };
        _repositoryMock.Setup(r => r.GetAll()).Returns(orders);

        // Act
        var result = _service.GetOrders(status: "PAID");

        // Assert
        Assert.Single(result);
        Assert.Equal("Paid", result.First().Status);
    }

    [Fact]
    public void GetOrders_FiltersBySearchQuery()
    {
        // Arrange
        var orders = new List<Order>
        {
            new Order { CustomerEmail = "alice@example.com", Items = new List<OrderItem>() },
            new Order { CustomerEmail = "bob@example.com", Items = new List<OrderItem>() }
        };
        _repositoryMock.Setup(r => r.GetAll()).Returns(orders);

        // Act
        var result = _service.GetOrders(query: "alice");

        // Assert
        Assert.Single(result);
        Assert.Equal("alice@example.com", result.First().CustomerEmail);
    }
}
