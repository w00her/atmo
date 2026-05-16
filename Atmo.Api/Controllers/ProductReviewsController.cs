using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ProductReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductReviewsController(AppDbContext db)
    {
        _db = db;
    }

    /// GET REVIEWS BY PRODUCT
    [HttpGet("{productId}")]
    public async Task<IActionResult> GetReviews(
        string productId)
    {
        if (!Guid.TryParse(
                productId,
                out var parsedProductId))
        {
            return BadRequest();
        }

        var reviews = await _db.ProductReviews
            .Where(x =>
                x.ProductId == parsedProductId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(reviews);
    }

    /// CREATE REVIEW
    [HttpPost]
    public async Task<IActionResult> CreateReview(
        [FromBody] CreateProductReviewDto dto)
    {
        var product = await _db.Products
            .FirstOrDefaultAsync(x =>
                x.Id == dto.ProductId);

        if (product == null)
        {
            return NotFound(
                "Product not found");
        }

        var review = new ProductReview
        {
            Id = Guid.NewGuid(),

            ProductId = dto.ProductId,

            Name = dto.Name,

            Email = dto.Email,

            Rating = dto.Rating,

            Text = dto.Text,

            Images = dto.Images ?? [],

            LikesCount = 0,

            DislikesCount = 0,

            CreatedAt = DateTime.UtcNow
        };

        _db.ProductReviews.Add(review);

        await _db.SaveChangesAsync();

        /// 🔥 RECALCULATE PRODUCT RATING
        var reviews = await _db.ProductReviews
            .Where(x =>
                x.ProductId == dto.ProductId)
            .ToListAsync();

        product.Rating = Convert.ToDecimal(
            reviews.Average(x => x.Rating)
        );

        product.ReviewsCount = reviews.Count;

        await _db.SaveChangesAsync();

        return Ok(review);
    }
}