using Workshop.Api.Domain;

namespace Workshop.Api.Data;

/// <summary>
/// Intentionally naïve in-memory store. The controller currently reaches into this directly.
/// Part of the workshop is to introduce proper service/repository abstractions.
/// </summary>
public class FakeOrderStore
{
    private readonly object _lock = new();
    private readonly List<Order> _orders = new();

    public FakeOrderStore()
    {
        // Seed data (a few questionable decisions are intentional for the refactoring exercise).
        _orders.Add(new Order
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            CustomerEmail = "alice@example.com",
            TotalAmount = 42.50m,
            Currency = "EUR",
            Status = OrderStatus.Created,
            CreatedUtc = DateTimeOffset.UtcNow.AddDays(-2),
            Items =
            [
                new OrderItem { Sku = "BOOK-001", Quantity = 1, UnitPrice = 42.50m }
            ]
        });

        _orders.Add(new Order
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            CustomerEmail = "bob@example.com",
            TotalAmount = 199.99m,
            Currency = "EUR",
            Status = OrderStatus.Paid,
            CreatedUtc = DateTimeOffset.UtcNow.AddDays(-1),
            Items =
            [
                new OrderItem { Sku = "GADGET-123", Quantity = 1, UnitPrice = 199.99m }
            ]
        });
    }

    public List<Order> GetAllUnsafe() => _orders; // unsafe by design

    public Order? Find(Guid id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }

    public void Add(Order order)
    {
        lock (_lock)
        {
            _orders.Add(order);
        }
    }

    public bool Delete(Guid id)
    {
        lock (_lock)
        {
            var existing = _orders.FirstOrDefault(o => o.Id == id);
            if (existing is null) return false;
            _orders.Remove(existing);
            return true;
        }
    }
}
