using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Atmo.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _email;
    private readonly IJwtTokenService _jwt;
    private readonly IConfiguration _config;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        IEmailSender email,
        IJwtTokenService jwt,
        IConfiguration config)
    {
        _userManager = userManager;
        _email = email;
        _jwt = jwt;
        _config = config;
    }

    // ================= REGISTER =================
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email and password are required.");

        var exists = await _userManager.FindByEmailAsync(email);
        if (exists != null)
            return Conflict("Email already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = false
        };

        var result = await _userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        await _userManager.AddToRoleAsync(user, "User");

        // 🔐 TOKEN
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var tokenEncoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        // ✅ ВАЖНО — берём из config
        var baseUrl = _config["App:BaseUrl"] ?? "http://localhost:5249";

        var verifyUrl =
            $"{baseUrl}/api/auth/verify-email?email={Uri.EscapeDataString(email)}&token={tokenEncoded}";

        var html = $@"
            <h2>Atmo</h2>
            <p>Confirm your email:</p>
            <a href='{verifyUrl}'>CONFIRM EMAIL</a>
        ";

        try
        {
            await _email.SendAsync(email, "Confirm your email", html);
        }
        catch (Exception ex)
        {
            Console.WriteLine("EMAIL ERROR: " + ex.Message);
        }

        return Ok(new
        {
            message = "Registered successfully. Please confirm your email.",
            verifyUrl // 👈 для теста
        });
    }

    // ================= VERIFY EMAIL =================
    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail(
        [FromQuery] string email,
        [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return BadRequest("Invalid request.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return NotFound("User not found.");

        if (user.EmailConfirmed)
            return Ok("Email already confirmed.");

        try
        {
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));
        }
        catch
        {
            return BadRequest("Invalid token.");
        }

        return Ok("Email confirmed successfully.");
    }

    // ================= LOGIN =================
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email and password are required.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return Unauthorized("Invalid credentials.");

        if (!user.EmailConfirmed)
            return Unauthorized("Email is not confirmed.");

        var valid = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!valid)
            return Unauthorized("Invalid credentials.");

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwt.CreateAccessToken(user, roles);

        return Ok(new
        {
            accessToken = token,
            tokenType = "Bearer",
            expiresInMinutes = 60
        });
    }

    // ================= FORGOT PASSWORD =================
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email))
            return BadRequest("Email is required.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null || !user.EmailConfirmed)
            return Ok(new { message = "If the email exists, we sent a reset link." });

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var tokenEncoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

        var frontend = _config["App:FrontendUrl"] ?? "http://localhost:3000";

        var link =
            $"{frontend}/reset-password?email={Uri.EscapeDataString(email)}&token={tokenEncoded}";

        var html = $@"
            <h2>Reset password</h2>
            <a href='{link}'>RESET PASSWORD</a>
        ";

        try
        {
            await _email.SendAsync(email, "Reset password", html);
        }
        catch (Exception ex)
        {
            Console.WriteLine("EMAIL ERROR: " + ex.Message);
        }

        return Ok(new { message = "If the email exists, we sent a reset link." });
    }

    // ================= RESET PASSWORD =================
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();
        var token = dto.Token ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return BadRequest("Invalid request.");

        if (dto.NewPassword != dto.ConfirmPassword)
            return BadRequest("Passwords do not match.");

        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
            return BadRequest("Invalid token.");

        try
        {
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));
        }
        catch
        {
            return BadRequest("Invalid token.");
        }

        return Ok(new { message = "Password reset successfully." });
    }
}