using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> GetAll()
        {
            var products = await _db.Products.ToListAsync();

            return Ok(products.Select(p => new
            {
                id = p.Id,
                title = p.Name,
                imageUrl = p.ImageUrl,
                images = p.Images,

                price = p.Price,
                oldPrice = p.OldPrice,

                brand = p.Brand,
                barcode = p.Barcode,

                rating = p.Rating,
                reviewsCount = p.ReviewsCount,
                views = p.Views,

                category = p.Category,
                volume = p.Volume,

                description = p.Description
            }));
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _db.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Товар не знайдено"
                });
            }

            // 🔥 увеличиваем просмотры
            product.Views += 1;

            await _db.SaveChangesAsync();

            return Ok(new
            {
                id = product.Id,
                title = product.Name,
                imageUrl = product.ImageUrl,
                images = product.Images,

                price = product.Price,
                oldPrice = product.OldPrice,

                brand = product.Brand,
                barcode = product.Barcode,

                rating = product.Rating,
                reviewsCount = product.ReviewsCount,
                views = product.Views,

                category = product.Category,
                volume = product.Volume,

                description = product.Description
            });
        }

        // ================= GET BY BARCODE =================
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var product = await _db.Products
                .FirstOrDefaultAsync(p => p.Barcode == barcode);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Товар не знайдено"
                });
            }

            return Ok(new
            {
                id = product.Id,
                title = product.Name,
                imageUrl = product.ImageUrl,
                images = product.Images,

                price = product.Price,
                oldPrice = product.OldPrice,

                brand = product.Brand,
                barcode = product.Barcode,

                rating = product.Rating,
                reviewsCount = product.ReviewsCount,
                views = product.Views,

                category = product.Category,
                volume = product.Volume,

                description = product.Description
            });
        }

        // ================= SEARCH =================
        [HttpGet("search")]
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Ok(new List<object>());
            }

            query = query.ToLower();

            var products = await _db.Products
                .Where(x =>
                    x.Name.ToLower().Contains(query) ||
                    x.Category.ToLower().Contains(query) ||
                    (x.Brand != null &&
                     x.Brand.ToLower().Contains(query)))
                .Take(20)
                .ToListAsync();

            return Ok(products.Select(p => new
            {
                id = p.Id,
                title = p.Name,
                imageUrl = p.ImageUrl,
                images = p.Images,

                price = p.Price,
                oldPrice = p.OldPrice,

                brand = p.Brand,
                barcode = p.Barcode,

                rating = p.Rating,
                reviewsCount = p.ReviewsCount,
                views = p.Views,

                category = p.Category,
                volume = p.Volume,

                description = p.Description
            }));
        }

        // ================= CREATE =================
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(
            [FromBody] Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
            {
                return BadRequest(
                    "Name is required");
            }

            if (product.Price <= 0)
            {
                return BadRequest(
                    "Price must be greater than 0");
            }

            if (string.IsNullOrWhiteSpace(product.Category))
            {
                return BadRequest(
                    "Category is required");
            }

            product.Id = Guid.NewGuid();

            product.CreatedAt =
                DateTime.UtcNow;

            product.Rating = 0;

            product.ReviewsCount = 0;

            product.Views = 0;

            _db.Products.Add(product);

            await _db.SaveChangesAsync();

            return Ok(product);
        }

        // ================= UPDATE =================
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] Product updated)
        {
            var product =
                await _db.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            product.Name = updated.Name;

            product.Price = updated.Price;

            product.OldPrice = updated.OldPrice;

            product.ImageUrl = updated.ImageUrl;

            product.Images = updated.Images;

            product.Description =
                updated.Description;

            product.Brand = updated.Brand;

            product.Barcode =
                updated.Barcode;

            product.Category =
                updated.Category;

            product.Volume =
                updated.Volume;

            await _db.SaveChangesAsync();

            return Ok(product);
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product =
                await _db.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _db.Products.Remove(product);

            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Deleted"
            });
        }
    }
}