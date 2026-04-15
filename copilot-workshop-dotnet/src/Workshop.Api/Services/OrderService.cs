using Workshop.Api.Contracts;
using Workshop.Api.Domain;
using Workshop.Api.Repositories;

namespace Workshop.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public IEnumerable<OrderResponse> GetOrders(string? status = null, string? query = null)
    {
        var orders = _repository.GetAll();

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                orders = orders.Where(x => x.Status == orderStatus);
            }
            else
            {
                // In a real app, we might throw a validation exception here
                // For now, we follow the previous behavior of returning unknown status error in controller
                // but let's make it more robust by returning empty and letting controller handle it or handle it here
                return Enumerable.Empty<OrderResponse>();
            }
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            orders = orders.Where(x =>
                (x.CustomerEmail != null && x.CustomerEmail.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                x.Items.Any(i => i.Sku != null && i.Sku.Contains(query, StringComparison.OrdinalIgnoreCase)));
        }

        return orders.Select(OrderResponse.FromDomain).ToList();
    }

    public Order? GetOrderById(Guid id)
    {
        return _repository.GetById(id);
    }

    public OrderResponse CreateOrder(CreateOrderRequest request)
    {
        // Total calculation logic
        decimal total = 0m;
        var orderItems = new List<OrderItem>();

        if (request.Items != null)
        {
            foreach (var item in request.Items)
            {
                if (item == null) continue;
                
                // Price/Qty validation could happen here, but we'll stick to logic for now
                total += item.Price * item.Qty;
                
                orderItems.Add(new OrderItem
                {
                    Sku = item.Sku ?? "UNKNOWN",
                    Quantity = item.Qty,
                    UnitPrice = item.Price
                });
            }
        }

        // Apply discount logic (New Feature)
        decimal discountAmount = 0m;
        if (request.DiscountCode == "COV10")
        {
            discountAmount = total * 0.1m; // 10% discount
            total -= discountAmount;
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerEmail = request.Email?.Trim() ?? "",
            Currency = request.currency ?? "EUR",
            TotalAmount = total,
            DiscountAmount = discountAmount,
            AppliedDiscountCode = request.DiscountCode,
            Status = OrderStatus.Created,
            CreatedUtc = DateTimeOffset.UtcNow,
            Items = orderItems
        };

        _repository.Add(order);

        return OrderResponse.FromDomain(order);
    }

    public Order? UpdateOrderStatus(Guid id, string newStatus)
    {
        var order = _repository.GetById(id);
        if (order == null) return null;

        if (Enum.TryParse<OrderStatus>(newStatus, true, out var status))
        {
            // Business Rule: Transition validation can be added here
            // e.g. if (order.Status == OrderStatus.Shipped && status == OrderStatus.Created) throw ...
            
            order.Status = status;
            return order;
        }

        return null;
    }

    public bool DeleteOrder(Guid id)
    {
        return _repository.Delete(id);
    }
}
