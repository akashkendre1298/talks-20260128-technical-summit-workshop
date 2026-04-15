using Workshop.Api.Domain;

namespace Workshop.Api.Repositories;

public interface IOrderRepository
{
    IEnumerable<Order> GetAll();
    Order? GetById(Guid id);
    void Add(Order order);
    bool Delete(Guid id);
}
