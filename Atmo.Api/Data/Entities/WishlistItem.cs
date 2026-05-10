using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Atmo.Api.Data.Entities;

[Table("Wishlist")]
public class WishlistItem
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid ProductId { get; set; }

    public ApplicationUser User { get; set; } = null!;

    public Product Product { get; set; } = null!;
}