using Atmo.Api.Data;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetOrders()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim);

        var orders = await _db.Orders
            .Include(x => x.Items)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        var result = orders.Select(x => new OrderDto
        {
            Id = x.Id,
            OrderNumber = x.OrderNumber,
            Total = x.Total,
            Status = x.Status,
            CreatedAt = x.CreatedAt,
            Items = x.Items
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(Guid id)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim);

        var order = await _db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.UserId == userId);

        if (order == null)
            return NotFound();

        return Ok(new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Total = order.Total,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            Items = order.Items
        });
    }

    [HttpPost("create-from-cart")]
    public async Task<ActionResult> CreateOrder(
        CreateOrderDto dto)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
            return Unauthorized();

        var userId = Guid.Parse(userIdClaim);

        var cartItems = await _db.CartItems
            .Where(x => x.UserId == userId)
            .ToListAsync();

        if (!cartItems.Any())
            return BadRequest("Cart is empty");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            OrderNumber = Random.Shared
                .Next(100000000, 999999999)
                .ToString(),
            Status = "Created",
            CreatedAt = DateTime.UtcNow,
            Total = cartItems.Sum(x =>
                x.Price * x.Quantity),
        };

        _db.Orders.Add(order);

        foreach (var item in cartItems)
        {
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                ProductImage = item.ProductImageUrl,
                Volume = item.Volume ?? "",
                Price = item.Price,
                Quantity = item.Quantity,
            };

            _db.OrderItems.Add(orderItem);
        }

        _db.CartItems.RemoveRange(cartItems);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            order.Id,
            order.OrderNumber
        });
    }
}