using Workshop.Api.Contracts;
using Workshop.Api.Services;
using Xunit;

namespace Workshop.Api.UnitTests;

public class OrderValidatorTests
{
    [Theory]
    [InlineData("invalid-email")]
    [InlineData("test@domain")]
    [InlineData("@missinguser.com")]
    [InlineData("user@missingtld.")]
    public void ValidateAndSanitize_InvalidEmails_ReturnsErrors(string email)
    {
        var request = new CreateOrderRequest { Email = email };
        var errors = OrderValidator.ValidateAndSanitize(request);
        Assert.Contains(errors, e => e.Contains("Invalid email format"));
    }

    [Fact]
    public void ValidateAndSanitize_StripsHtmlFromSku()
    {
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "<script>alert('xss')</script>PRODUCT-1", Qty = 1, Price = 10 }
            }
        };

        OrderValidator.ValidateAndSanitize(request);

        Assert.Equal("alert(&#39;xss&#39;)PRODUCT-1", request.Items[0].Sku);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000001)] // Max limit check
    public void ValidateAndSanitize_InvalidQuantities_ReturnsErrors(int qty)
    {
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "SKU", Qty = qty, Price = 10 }
            }
        };

        var errors = OrderValidator.ValidateAndSanitize(request);
        Assert.NotEmpty(errors);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000000001)] // Max price check
    public void ValidateAndSanitize_InvalidPrices_ReturnsErrors(decimal price)
    {
        var request = new CreateOrderRequest
        {
            Email = "test@example.com",
            Items = new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest { Sku = "SKU", Qty = 1, Price = price }
            }
        };

        var errors = OrderValidator.ValidateAndSanitize(request);
        Assert.NotEmpty(errors);
    }
}
