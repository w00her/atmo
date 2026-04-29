using System.Security.Cryptography;
using System.Text;

namespace Atmo.Api.Services;

public static class Security
{
    public static string HashPassword(string password)
    {
        // Для учебного проекта ок, но лучше потом заменить на BCrypt/Argon2
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes); // 64 hex
    }

    public static string NewToken()
    {
        // 32 байта = 256 бит
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .Replace("+", "-").Replace("/", "_").Replace("=", "");
    }

    public static string HashToken(string token)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes);
    }
}
