using Workshop.Api.Contracts;
using Workshop.Api.Domain;

namespace Workshop.Api.Services;

public interface IOrderService
{
    IEnumerable<OrderResponse> GetOrders(string? status = null, string? query = null);
    Order? GetOrderById(Guid id);
    OrderResponse CreateOrder(CreateOrderRequest request);
    Order? UpdateOrderStatus(Guid id, string newStatus);
    bool DeleteOrder(Guid id);
}
