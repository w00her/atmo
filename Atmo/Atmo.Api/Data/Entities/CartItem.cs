using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Data.Entities;

public class CartItem
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = default!;

    [Required]
    public Guid ProductId { get; set; }

    [Required]
    [MaxLength(255)]
    public string ProductName { get; set; } = default!;

    [MaxLength(500)]
    public string ProductImageUrl { get; set; } = default!;

    public decimal Price { get; set; }

    [MaxLength(100)]
    public string? Volume { get; set; }

    public int Quantity { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}