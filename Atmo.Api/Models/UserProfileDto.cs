namespace Atmo.Api.Models;

public class UserProfileDto
{
    public string Email { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string MiddleName { get; set; } = default!;
    public string BirthDate { get; set; } = default!;
    public string Gender { get; set; } = default!;
}