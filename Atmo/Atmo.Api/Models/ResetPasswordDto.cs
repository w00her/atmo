namespace Atmo.Api.Models;

public record ResetPasswordDto(string Email, string Token, string NewPassword, string ConfirmPassword);
