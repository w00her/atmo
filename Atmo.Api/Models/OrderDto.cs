namespace Atmo.Api.Models;

public class OrderDto
{
    public Guid Id { get; set; }

    public string OrderNumber { get; set; } = "";

    public decimal Total { get; set; }

    public string Status { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}   