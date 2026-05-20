using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Models;

public class OrderItem
{
    [Key]
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public string ProductName { get; set; } = "";

    public string ProductImage { get; set; } = "";

    public string Volume { get; set; } = "";

    public decimal Price { get; set; }

    public int Quantity { get; set; }
}