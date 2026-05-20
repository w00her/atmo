namespace Atmo.Api.Models;

public class CreateOrderDto
{
    public string DeliveryAddress { get; set; } = "";

    public string PaymentMethod { get; set; } = "";
}