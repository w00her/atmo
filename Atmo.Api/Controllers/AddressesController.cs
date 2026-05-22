using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/addresses")]
[Authorize]
public class AddressesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AddressesController(
        AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult>
        GetAddresses()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var addresses =
            await _db.Addresses
                .Where(x =>
                    x.UserId ==
                    Guid.Parse(userId))
                .OrderByDescending(x =>
                    x.IsDefault)
                .ThenByDescending(x =>
                    x.CreatedAt)
                .ToListAsync();

        return Ok(addresses);
    }

    [HttpPost]
    public async Task<ActionResult>
        CreateAddress(
            CreateAddressDto dto)
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        if (dto.IsDefault)
        {
            var oldDefaults =
                await _db.Addresses
                    .Where(x =>
                        x.UserId ==
                        Guid.Parse(userId))
                    .ToListAsync();

            foreach (var item
                in oldDefaults)
            {
                item.IsDefault = false;
            }
        }

        var address = new Address
        {
            Id = Guid.NewGuid(),

            UserId =
                Guid.Parse(userId),

            City = dto.City,

            AddressLine =
                dto.AddressLine,

            Type = dto.Type,

            IsDefault =
                dto.IsDefault,
        };

        _db.Addresses.Add(address);

        await _db.SaveChangesAsync();

        return Ok(address);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult>
        UpdateAddress(
            Guid id,
            UpdateAddressDto dto)
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var address =
            await _db.Addresses
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId ==
                    Guid.Parse(userId));

        if (address == null)
            return NotFound();

        if (dto.IsDefault)
        {
            var oldDefaults =
                await _db.Addresses
                    .Where(x =>
                        x.UserId ==
                        Guid.Parse(userId))
                    .ToListAsync();

            foreach (var item
                in oldDefaults)
            {
                item.IsDefault = false;
            }
        }

        address.City =
            dto.City;

        address.AddressLine =
            dto.AddressLine;

        address.Type =
            dto.Type;

        address.IsDefault =
            dto.IsDefault;

        await _db.SaveChangesAsync();

        return Ok(address);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult>
        DeleteAddress(Guid id)
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var address =
            await _db.Addresses
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId ==
                    Guid.Parse(userId));

        if (address == null)
            return NotFound();

        _db.Addresses.Remove(address);

        await _db.SaveChangesAsync();

        return Ok();
    }
}