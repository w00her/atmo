using Atmo.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Atmo.Api.Data.Entities;

[ApiController]
[Route("api/wishlist")]
[Authorize]
public class WishlistController : ControllerBase
{
    private readonly AppDbContext _db;

    public WishlistController(AppDbContext db)
    {
        _db = db;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = GetUserId();

        var items = await _db.Wishlist
            .Where(x => x.UserId == userId)
            .Select(x => x.ProductId)
            .ToListAsync();

        return Ok(items);
    }

    [HttpPost("{productId}")]
    public async Task<IActionResult> Toggle(Guid productId)
    {
        var userId = GetUserId();

        var item = await _db.Wishlist
            .FirstOrDefaultAsync(x =>
                x.UserId == userId && x.ProductId == productId);

        if (item != null)
        {
            _db.Wishlist.Remove(item);
            await _db.SaveChangesAsync();
            return Ok(false);
        }

        _db.Wishlist.Add(new WishlistItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ProductId = productId
        });

        await _db.SaveChangesAsync();

        return Ok(true);
    }
}