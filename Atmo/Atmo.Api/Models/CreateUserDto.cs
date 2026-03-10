namespace Atmo.Api.Models;

// Used in POST /api/users.
public record CreateUserDto(
    string Email,
    string Password
);
