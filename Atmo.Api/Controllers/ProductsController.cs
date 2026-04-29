using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace Atmo.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? category,
            [FromQuery] string? search,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? brand,
            [FromQuery] string? sort,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var query = _db.Products
                .AsNoTracking()
                .AsQueryable();

            // 🔎 SEARCH
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    EF.Functions.ILike(p.Name, $"%{search}%"));
            }

            // 📦 CATEGORY
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p =>
                    EF.Functions.ILike(p.Category, category));
            }

            // 💰 PRICE
            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            // 🏷 BRAND
            if (!string.IsNullOrWhiteSpace(brand))
            {
                var brands = brand.Split(',');
                query = query.Where(p =>
                    p.Brand != null && brands.Contains(p.Brand));
            }

            var total = await query.CountAsync();

            // 🔥 SORT
            query = sort switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "rating" => query.OrderByDescending(p => p.Rating),
                _ => query.OrderByDescending(p => p.CreatedAt),
            };

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                total,
                page,
                pageSize,
                items = products.Select(p => new
                {
                    id = p.Id,
                    title = p.Name,
                    imageUrl = p.ImageUrl,
                    price = p.Price,
                    oldPrice = p.OldPrice,
                    rating = p.Rating,
                    reviewsCount = p.ReviewsCount,
                    barcode = p.Barcode,
                    category = p.Category,
                    brand = p.Brand,
                    volume = p.Volume // ✅ FIX
                })
            });
        }

        // ================= GET BY BARCODE =================
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _db.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
                return NotFound(new { message = "Товар не знайдено" });

            return Ok(new
            {
                id = product.Id,
                title = product.Name,
                imageUrl = product.ImageUrl,
                price = product.Price,
                oldPrice = product.OldPrice,
                rating = product.Rating,
                reviewsCount = product.ReviewsCount,
                barcode = product.Barcode,
                category = product.Category,
                brand = product.Brand,
                volume = product.Volume // ✅ FIX
            });
        }

        // ================= CREATE =================
        [HttpPost]
        [Authorize] // 🔥 УБРАЛ ADMIN
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                return BadRequest("Name is required");

            if (product.Price <= 0)
                return BadRequest("Price must be greater than 0");

            if (string.IsNullOrWhiteSpace(product.Category))
                return BadRequest("Category is required");

            product.Id = Guid.NewGuid();
            product.CreatedAt = DateTime.UtcNow;
            product.Rating = 0;
            product.ReviewsCount = 0;

            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return Ok(product);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(Guid id, [FromBody] Product updated)
        {
            var product = await _db.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.Name = updated.Name;
            product.Price = updated.Price;
            product.ImageUrl = updated.ImageUrl;
            product.OldPrice = updated.OldPrice;
            product.Barcode = updated.Barcode;
            product.Category = updated.Category;
            product.Brand = updated.Brand;
            product.Volume = updated.Volume; // ✅ FIX

            await _db.SaveChangesAsync();

            return Ok(product);
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _db.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Deleted" });
        }
    }

}