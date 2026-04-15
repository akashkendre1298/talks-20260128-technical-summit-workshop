namespace Workshop.Api.Domain;

public class Order
{
    public Guid Id { get; set; }
    public string CustomerEmail { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public OrderStatus Status { get; set; } = OrderStatus.Created;
    public DateTimeOffset CreatedUtc { get; set; } = DateTimeOffset.UtcNow;
    public decimal DiscountAmount { get; set; }
    public string? AppliedDiscountCode { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
