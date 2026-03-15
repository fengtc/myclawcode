using myclawcode.Models;

namespace myclawcode.Services;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetAllAsync(string? userId, string? status);
    Task<Order?> GetByIdAsync(string id);
    Task<Order> CreateAsync(CreateOrderRequest request);
    Task<(bool ok, string? error, Order? order)> UpdateStatusAsync(string id, string status);
}
