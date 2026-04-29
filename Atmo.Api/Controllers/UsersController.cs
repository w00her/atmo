using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET api/users
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<List<UserResponseDto>>> GetAll()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .Select(u => new UserResponseDto(
                u.Id,
                u.Email ?? "",
                u.CreatedAtUtc
            ))
            .ToListAsync();

        return Ok(users);
    }

    // POST api/users
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create(CreateUserDto dto)
    {
        var email = (dto.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Email and password are required");

        var exists = await _userManager.FindByEmailAsync(email);
        if (exists != null)
            return Conflict("Email already exists");

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var res = await _userManager.CreateAsync(user, dto.Password);
        if (!res.Succeeded)
            return BadRequest(res.Errors.Select(e => e.Description));

        await _userManager.AddToRoleAsync(user, "User");

        return Ok(new UserResponseDto(
            user.Id,
            user.Email ?? "",
            user.CreatedAtUtc
        ));
    }

    // GET api/users/me
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        return Ok(new UserProfileDto
        {
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber ?? "+380",
            FirstName = user.FirstName ?? "",
            LastName = user.LastName ?? "",
            MiddleName = user.MiddleName ?? "",
            BirthDate = user.BirthDate?.ToString("dd.MM.yyyy") ?? "",
            Gender = user.Gender ?? "Жінка"
        });
    }

    // PUT api/users/me
    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserProfileDto dto)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        user.FirstName = dto.FirstName?.Trim();
        user.LastName = dto.LastName?.Trim();
        user.MiddleName = dto.MiddleName?.Trim();
        user.Gender = string.IsNullOrWhiteSpace(dto.Gender)
            ? "Жінка"
            : dto.Gender.Trim();
        user.PhoneNumber = dto.PhoneNumber?.Trim();

        if (string.IsNullOrWhiteSpace(dto.BirthDate))
        {
            user.BirthDate = null;
        }
        else
        {
            var parsed = DateTime.TryParseExact(
                dto.BirthDate.Trim(),
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDate);

            if (!parsed)
                return BadRequest("BirthDate must be in format dd.MM.yyyy.");

            user.BirthDate = birthDate;
        }

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(new { message = "Profile updated successfully." });
    }
}