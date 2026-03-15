using Microsoft.AspNetCore.Mvc;
using myclawcode.Models;
using myclawcode.Services;

namespace myclawcode.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? userId, [FromQuery] string? status)
    {
        var orders = await orderService.GetAllAsync(userId, status);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var order = await orderService.GetByIdAsync(id);
        return order is null ? NotFound(new { error = "Order not found." }) : Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
        {
            return BadRequest(new { error = "UserId is required." });
        }

        if (request.Amount < 0)
        {
            return BadRequest(new { error = "Amount must be greater than or equal to 0." });
        }

        var order = await orderService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Status))
        {
            return BadRequest(new { error = "Status is required." });
        }

        var result = await orderService.UpdateStatusAsync(id, request.Status);
        if (!result.ok)
        {
            return result.error == "Order not found."
                ? NotFound(new { error = result.error })
                : BadRequest(new { error = result.error });
        }

        return Ok(result.order);
    }
}
