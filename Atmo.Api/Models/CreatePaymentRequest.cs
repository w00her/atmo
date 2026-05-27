namespace Atmo.Api.Models;

public class CreatePaymentRequest
{
    public decimal Amount { get; set; }

    public string Description { get; set; } = string.Empty;

    public string OrderId { get; set; } = string.Empty;
}