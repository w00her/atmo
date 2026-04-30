using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var items = await _db.CartItems
            .Where(x => x.UserId == user.Id)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.Id,
                x.ProductId,
                x.ProductName,
                x.ProductImageUrl,
                x.Price,
                x.Volume,
                x.Quantity,
                TotalPrice = x.Price * x.Quantity
            })
            .ToListAsync();

        var total = items.Sum(x => x.TotalPrice);

        return Ok(new
        {
            items,
            total
        });
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var existing = await _db.CartItems.FirstOrDefaultAsync(x =>
            x.UserId == user.Id &&
            x.ProductId == dto.ProductId &&
            x.Volume == dto.Volume);

        if (existing != null)
        {
            existing.Quantity += dto.Quantity;
        }
        else
        {
            var item = new CartItem
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                ProductId = dto.ProductId,
                ProductName = dto.ProductName,
                ProductImageUrl = dto.ProductImageUrl,
                Price = dto.Price,
                Volume = dto.Volume,
                Quantity = dto.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            _db.CartItems.Add(item);
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Item added to cart" });
    }

    [HttpPut("items/{id:guid}")]
    public async Task<IActionResult> UpdateItem(Guid id, [FromBody] UpdateCartItemDto dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var item = await _db.CartItems.FirstOrDefaultAsync(x =>
            x.Id == id && x.UserId == user.Id);

        if (item == null)
            return NotFound();

        if (dto.Quantity <= 0)
        {
            _db.CartItems.Remove(item);
        }
        else
        {
            item.Quantity = dto.Quantity;
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Cart updated" });
    }

    [HttpDelete("items/{id:guid}")]
    public async Task<IActionResult> DeleteItem(Guid id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        var item = await _db.CartItems.FirstOrDefaultAsync(x =>
            x.Id == id && x.UserId == user.Id);

        if (item == null)
            return NotFound();

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Item removed from cart" });
    }
}