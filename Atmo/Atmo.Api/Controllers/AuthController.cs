using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Atmo.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Web;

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

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email and Password are required.");

        var exists = await _userManager.FindByEmailAsync(email);
        if (exists != null)
            return Conflict("Email already exists.");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = false
        };

        var createRes = await _userManager.CreateAsync(user, dto.Password);
        if (!createRes.Succeeded)
            return BadRequest(createRes.Errors.Select(e => e.Description));

        await _userManager.AddToRoleAsync(user, "User");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var tokenEncoded = HttpUtility.UrlEncode(token);

        var publicUrl = _config["App:PublicUrl"] ?? $"{Request.Scheme}://{Request.Host}";

        var verifyUrl =
            $"{publicUrl}/api/auth/verify-email?token={tokenEncoded}&email={Uri.EscapeDataString(email)}";

        var html = $@"
            <h2>Atmo: confirm your email</h2>
            <p>Click to confirm:</p>
            <p><a href=""{verifyUrl}"">Confirm email</a></p>
            <p>If you didn't request this, ignore this email.</p>
        ";

        await _email.SendAsync(email, "Confirm your email", html);

        return Ok(new { message = "Registered. Check your email to confirm." });
    }

    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromQuery] string email, [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return BadRequest("email and token are required.");

        email = email.Trim().ToLowerInvariant();

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return NotFound("User not found.");

        if (user.EmailConfirmed)
            return Ok(new { message = "Email already confirmed." });

        var tokenDecoded = HttpUtility.UrlDecode(token);

        var res = await _userManager.ConfirmEmailAsync(user, tokenDecoded);
        if (!res.Succeeded)
            return BadRequest(res.Errors.Select(e => e.Description));

        return Ok(new { message = "Email confirmed successfully. Now you can login." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email and password are required.");

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return Unauthorized("Invalid credentials.");

        var ok = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!ok)
            return Unauthorized("Invalid credentials.");

        //if (!user.EmailConfirmed)
        //    return BadRequest("Email is not confirmed.");

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwt.CreateAccessToken(user, roles);

        return Ok(new
        {
            accessToken = token,
            tokenType = "Bearer",
            expiresInMinutes = 60
        });
    }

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
        var tokenEncoded = HttpUtility.UrlEncode(token);

        var frontUrl = _config["App:FrontendUrl"] ?? "http://localhost:5173";

        var link =
            $"{frontUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={tokenEncoded}";

        var html = $@"
            <h2>Atmo: reset your password</h2>
            <p>Click the link to set a new password:</p>
            <p><a href=""{link}"">Reset password</a></p>
            <p>This link expires in 30 minutes.</p>
            <p>If you didn't request this, ignore this email.</p>
        ";

        await _email.SendAsync(email, "Reset your password", html);

        return Ok(new { message = "If the email exists, we sent a reset link." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();
        var token = (dto.Token ?? "").Trim();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return BadRequest("Email and token are required.");

        if (string.IsNullOrWhiteSpace(dto.NewPassword) || string.IsNullOrWhiteSpace(dto.ConfirmPassword))
            return BadRequest("NewPassword and ConfirmPassword are required.");

        if (dto.NewPassword != dto.ConfirmPassword)
            return BadRequest("Passwords do not match.");

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
            return BadRequest("Invalid token.");

        var tokenDecoded = HttpUtility.UrlDecode(token);

        var res = await _userManager.ResetPasswordAsync(user, tokenDecoded, dto.NewPassword);
        if (!res.Succeeded)
            return BadRequest(res.Errors.Select(e => e.Description));

        return Ok(new { message = "Password reset successfully. You can login now." });
    }
}