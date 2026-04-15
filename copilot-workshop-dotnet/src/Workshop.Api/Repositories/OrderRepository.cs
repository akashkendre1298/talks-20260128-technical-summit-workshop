using Workshop.Api.Data;
using Workshop.Api.Domain;

namespace Workshop.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly FakeOrderStore _store;

    public OrderRepository(FakeOrderStore store)
    {
        _store = store;
    }

    public IEnumerable<Order> GetAll()
    {
        // Return a copy to ensure thread safety and prevents direct modification of internal list
        return _store.GetAllUnsafe().ToList();
    }

    public Order? GetById(Guid id)
    {
        return _store.Find(id);
    }

    public void Add(Order order)
    {
        _store.Add(order);
    }

    public bool Delete(Guid id)
    {
        return _store.Delete(id);
    }
}
