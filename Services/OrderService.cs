using Microsoft.EntityFrameworkCore;
using myclawcode.Data;
using myclawcode.Models;

namespace myclawcode.Services;

public class OrderService(AppDbContext dbContext) : IOrderService
{
    private static readonly Dictionary<string, string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Created"] = "Created",
        ["Paid"] = "Paid",
        ["Cancelled"] = "Cancelled",
        ["Completed"] = "Completed"
    };

    public async Task<IEnumerable<Order>> GetAllAsync(string? userId, string? status)
    {
        var query = dbContext.Orders.AsQueryable();

        if (!string.IsNullOrWhiteSpace(userId))
        {
            query = query.Where(x => x.UserId == userId);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = NormalizeStatus(status);
            if (normalizedStatus is null)
            {
                return [];
            }

            query = query.Where(x => x.Status == normalizedStatus);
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
            Id = $"ORD{now:yyyyMMddHHmmssfff}{Guid.NewGuid():N}"[..29],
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

        var normalizedStatus = NormalizeStatus(status);
        if (normalizedStatus is null)
        {
            return (false, "Invalid order status.", null);
        }

        if (!IsValidTransition(order.Status, normalizedStatus))
        {
            return (false, $"Invalid status transition: {order.Status} -> {normalizedStatus}.", null);
        }

        order.Status = normalizedStatus;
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

    private static string? NormalizeStatus(string status)
    {
        var trimmed = status.Trim();
        return AllowedStatuses.TryGetValue(trimmed, out var normalizedStatus)
            ? normalizedStatus
            : null;
    }
}
