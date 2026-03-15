using Microsoft.EntityFrameworkCore;
using myclawcode.Data;
using myclawcode.Models;

namespace myclawcode.Services;

public class OrderService(AppDbContext dbContext) : IOrderService
{
    private static readonly HashSet<string> AllowedStatuses = ["Created", "Paid", "Cancelled", "Completed"];

    public async Task<IEnumerable<Order>> GetAllAsync(string? userId, string? status)
    {
        var query = dbContext.Orders.AsQueryable();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(x => x.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(string id)
    {
        return await dbContext.Orders.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Order> CreateAsync(CreateOrderRequest request)
    {
        var now = DateTime.UtcNow;
        var order = new Order
        {
            Id = $"ORD{now:yyyyMMddHHmmssfff}",
            UserId = request.UserId,
            Amount = request.Amount,
            Status = "Created",
            CreatedAt = now,
            UpdatedAt = now
        };

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        return order;
    }

    public async Task<(bool ok, string? error, Order? order)> UpdateStatusAsync(string id, string status)
    {
        var order = await GetByIdAsync(id);
        if (order is null)
        {
            return (false, "Order not found.", null);
        }

        if (!AllowedStatuses.Contains(status))
        {
            return (false, "Invalid order status.", null);
        }

        if (!IsValidTransition(order.Status, status))
        {
            return (false, $"Invalid status transition: {order.Status} -> {status}.", null);
        }

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
        return (true, null, order);
    }

    private static bool IsValidTransition(string current, string next)
    {
        if (current == next) return true;

        return current switch
        {
            "Created" => next is "Paid" or "Cancelled",
            "Paid" => next is "Completed" or "Cancelled",
            "Cancelled" => false,
            "Completed" => false,
            _ => false
        };
    }
}
