namespace Atmo.Api.Models;

public record UserResponseDto(
    Guid Id,
    string Email,
    DateTime CreatedAtUtc
);
