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

        // GET ALL + FILTERS + SORT + PAGINATION
        [HttpGet]
        public async Task<IActionResult> GetAll(
           string? category,
           string? search,
           decimal? minPrice,
           decimal? maxPrice,
           string? brand,
           string? sort,

           bool? isSale,
           bool? inStock,

           string? productType,
           string? gender,
           string? hairType,
           string? compositionFeature,
           string? country,

           int page = 1,
           int pageSize = 20)
        {
            IQueryable<Product> query =
                _db.Products.AsQueryable();

            // CATEGORY
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(x =>
                    x.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                query = query.Where(x =>
                    x.Name.ToLower().Contains(search) ||
                    (x.Brand != null &&
                     x.Brand.ToLower().Contains(search)));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(x =>
                    x.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(x =>
                    x.Price <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(brand))
            {
                var brands = brand
                    .Split(',', StringSplitOptions.RemoveEmptyEntries);

                query = query.Where(x =>
                    x.Brand != null &&
                    brands.Contains(x.Brand));
            }

            if (isSale == true)
            {
                query = query.Where(x => x.IsSale);
            }

            if (inStock == true)
            {
                query = query.Where(x => x.InStock);
            }

            if (!string.IsNullOrWhiteSpace(productType))
            {
                query = query.Where(x =>
                    x.ProductType == productType);
            }

            if (!string.IsNullOrWhiteSpace(gender))
            {
                query = query.Where(x =>
                    x.Gender == gender);
            }

            if (!string.IsNullOrWhiteSpace(hairType))
            {
                query = query.Where(x =>
                    x.HairType == hairType);
            }

            if (!string.IsNullOrWhiteSpace(compositionFeature))
            {
                query = query.Where(x =>
                    x.CompositionFeature ==
                    compositionFeature);
            }

            if (!string.IsNullOrWhiteSpace(country))
            {
                query = query.Where(x =>
                    x.Country == country);
            }

            // SORT
            switch (sort)
            {
                case "price_asc":
                    query = query.OrderBy(x => x.Price);
                    break;

                case "price_desc":
                    query = query.OrderByDescending(x => x.Price);
                    break;

                case "new":
                    query = query.OrderByDescending(x => x.CreatedAt);
                    break;

                default:
                    query = query.OrderByDescending(x => x.Views);
                    break;
            }

            var total = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                items = products.Select(p => new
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

                    description = p.Description,

                    isSale = p.IsSale,
                    inStock = p.InStock,

                    productType = p.ProductType,
                    gender = p.Gender,
                    hairType = p.HairType,

                    compositionFeature = p.CompositionFeature,
                    country = p.Country
                }),

                total,
                page,
                pageSize
            });
        }

        //  GET BY ID 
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

                description = product.Description,

                isSale = product.IsSale,
                inStock = product.InStock,

                productType = product.ProductType,
                gender = product.Gender,
                hairType = product.HairType,

                compositionFeature = product.CompositionFeature,
                country = product.Country
            });
        }

        // GET BY BARCODE 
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

                description = product.Description,

                isSale = product.IsSale,
                inStock = product.InStock,

                productType = product.ProductType,
                gender = product.Gender,
                hairType = product.HairType,

                compositionFeature = product.CompositionFeature,
                country = product.Country
            });
        }

        //  SEARCH 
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

                description = p.Description,

                isSale = p.IsSale,
                inStock = p.InStock,

                productType = p.ProductType,
                gender = p.Gender,
                hairType = p.HairType,

                compositionFeature = p.CompositionFeature,
                country = p.Country
            }));
        }

        //  CREATE 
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

        // UPDATE 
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

            product.IsSale =
                updated.IsSale;

            product.InStock =
                updated.InStock;

            product.ProductType =
                updated.ProductType;

            product.Gender =
                updated.Gender;

            product.HairType =
                updated.HairType;

            product.CompositionFeature =
    updated.CompositionFeature;

            product.Country =
                updated.Country;

            await _db.SaveChangesAsync();

            return Ok(product);
        }
       

        // DELETE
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