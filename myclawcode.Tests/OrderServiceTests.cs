using Microsoft.EntityFrameworkCore;
using myclawcode.Data;
using myclawcode.Models;
using myclawcode.Services;

namespace myclawcode.Tests;

public class OrderServiceTests
{
    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistOrder()
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);

        var order = await service.CreateAsync(new CreateOrderRequest
        {
            UserId = "U1001",
            Amount = 100
        });

        Assert.NotNull(order);
        Assert.StartsWith("ORD", order.Id);
        Assert.Equal("Created", order.Status);
        Assert.Single(db.Orders);
    }

    [Fact]
    public async Task CreateAsync_ShouldGenerateUniqueIdsForRapidCreates()
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);

        var first = await service.CreateAsync(new CreateOrderRequest { UserId = "U1", Amount = 10 });
        var second = await service.CreateAsync(new CreateOrderRequest { UserId = "U2", Amount = 20 });

        Assert.NotEqual(first.Id, second.Id);
        Assert.Equal(2, db.Orders.Count());
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldRejectInvalidTransition()
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);
        var order = await service.CreateAsync(new CreateOrderRequest
        {
            UserId = "U1001",
            Amount = 100
        });

        var paid = await service.UpdateStatusAsync(order.Id, "Paid");
        Assert.True(paid.ok);

        var invalid = await service.UpdateStatusAsync(order.Id, "Created");
        Assert.False(invalid.ok);
        Assert.Contains("Invalid status transition", invalid.error);
    }

    [Fact]
    public async Task GetAllAsync_ShouldFilterByUserIdAndStatus()
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);

        var a = await service.CreateAsync(new CreateOrderRequest { UserId = "U1", Amount = 10 });
        var b = await service.CreateAsync(new CreateOrderRequest { UserId = "U2", Amount = 20 });
        await service.UpdateStatusAsync(b.Id, "Paid");

        var filtered = await service.GetAllAsync("U2", "Paid");
        Assert.Single(filtered);
        Assert.Equal("U2", filtered.First().UserId);
        Assert.Equal("Paid", filtered.First().Status);
    }

    [Fact]
    public async Task GetAllAsync_ShouldTreatStatusFilterAsCaseInsensitive()
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);

        var order = await service.CreateAsync(new CreateOrderRequest { UserId = "U1", Amount = 10 });
        await service.UpdateStatusAsync(order.Id, "Paid");

        var filtered = await service.GetAllAsync("U1", "paid");
        Assert.Single(filtered);
        Assert.Equal("Paid", filtered.First().Status);
    }

    [Theory]
    [InlineData("paid")]
    [InlineData("PAID")]
    [InlineData(" paid ")]
    public async Task UpdateStatusAsync_ShouldTreatInputStatusAsCaseInsensitive(string inputStatus)
    {
        await using var db = CreateDbContext();
        var service = new OrderService(db);
        var order = await service.CreateAsync(new CreateOrderRequest
        {
            UserId = "U1001",
            Amount = 100
        });

        var result = await service.UpdateStatusAsync(order.Id, inputStatus);

        Assert.True(result.ok);
        Assert.NotNull(result.order);
        Assert.Equal("Paid", result.order!.Status);
    }
}
