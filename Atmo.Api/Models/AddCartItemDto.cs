using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Models;

public class AddCartItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = default!;

    [Required]
    public string ProductImageUrl { get; set; } = default!;

    [Required]
    public decimal Price { get; set; }

    public string? Volume { get; set; }

    [Range(1, 999)]
    public int Quantity { get; set; } = 1;
}