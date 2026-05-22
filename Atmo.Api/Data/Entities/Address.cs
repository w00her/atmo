using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Data.Entities;

public class Address
{
    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string City { get; set; } = "";

    public string AddressLine { get; set; } = "";

    public string Type { get; set; } = "";

    public bool IsDefault { get; set; }

    public DateTime CreatedAt { get; set; } =
        DateTime.UtcNow;

    public ApplicationUser? User { get; set; }
}