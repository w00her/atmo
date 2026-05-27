namespace Atmo.Api.Models;

public class CreateAddressDto
{
    public string City { get; set; } = "";

    public string AddressLine { get; set; } = "";

    public string Type { get; set; } = "";

    public bool IsDefault { get; set; }
}