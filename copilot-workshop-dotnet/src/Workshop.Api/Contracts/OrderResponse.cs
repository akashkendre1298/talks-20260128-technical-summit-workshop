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

    public static OrderResponse FromDomain(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            CustomerEmail = order.CustomerEmail,
            TotalAmount = order.TotalAmount,
            Currency = order.Currency,
            Status = order.Status.ToString(),
            CreatedUtc = order.CreatedUtc
        };
    }
}
