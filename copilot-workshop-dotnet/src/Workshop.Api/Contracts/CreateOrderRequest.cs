namespace Workshop.Api.Contracts;

/// <summary>
/// Intentionally inconsistent naming and missing validation attributes (workshop refactoring target).
/// </summary>
public class CreateOrderRequest
{
    public string? Email { get; set; }
    public string? currency { get; set; } // intentionally lower-case
    public string? DiscountCode { get; set; }
    public List<CreateOrderItemRequest>? Items { get; set; }
}

public class CreateOrderItemRequest
{
    public string? Sku { get; set; }
    public int Qty { get; set; } // intentionally abbreviated
    public decimal Price { get; set; } // unit price
}
