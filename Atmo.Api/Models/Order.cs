using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Models;

public class Order
{
    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string OrderNumber { get; set; } = "";

    public decimal Total { get; set; }

    public string Status { get; set; } = "Created";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = [];
}