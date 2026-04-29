using Microsoft.AspNetCore.Identity;

namespace Atmo.Api.Data.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MiddleName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? Gender { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}