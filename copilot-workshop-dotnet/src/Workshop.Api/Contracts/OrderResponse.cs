using Workshop.Api.Domain;

namespace Workshop.Api.Contracts;

public class OrderResponse
{
    public Guid Id { get; set; }
    public string CustomerEmail { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string Status { get; set; } = "";
    public DateTimeOffset CreatedUtc { get; set; }
    
    // New fields
    public decimal DiscountAmount { get; set; }
    public string? AppliedDiscountCode { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();

    public static OrderResponse FromDomain(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,
            Status = order.Status.ToString(),
            CreatedUtc = order.CreatedUtc,
            DiscountAmount = order.DiscountAmount,
            AppliedDiscountCode = order.AppliedDiscountCode,
            Items = order.Items.Select(i => new OrderItemResponse
            {
                Sku = i.Sku,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
}

public class OrderItemResponse
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
