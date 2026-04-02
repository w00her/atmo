using Atmo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/test-email")]
public class TestEmailController : ControllerBase
{
    private readonly IEmailService _email;

    public TestEmailController(IEmailService email)
    {
        _email = email;
    }

    public record SendTestEmailDto(string ToEmail);

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendTestEmailDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ToEmail))
            return BadRequest("ToEmail is required");

        await _email.SendAsync(
            dto.ToEmail,
            "Atmo test email ✅",
            "<h2>SendGrid works!</h2><p>This is a test email from Atmo.Api.</p>"
        );

        return Ok(new { status = "sent", to = dto.ToEmail });
    }
}
