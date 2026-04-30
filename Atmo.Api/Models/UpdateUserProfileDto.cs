using System.ComponentModel.DataAnnotations;

namespace Atmo.Api.Models;

public class UpdateUserProfileDto
{
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    public string? BirthDate { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }
}