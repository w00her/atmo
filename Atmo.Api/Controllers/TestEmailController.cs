using Atmo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/test-email")]
public class TestEmailController : ControllerBase
{
    private readonly IEmailSender _email;

    public TestEmailController(IEmailSender email)
    {
        _email = email;
    }

    public record SendTestEmailDto(string ToEmail);

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendTestEmailDto dto)
    {
        Console.WriteLine("🔥 CONTROLLER START");

        try
        {
            await _email.SendAsync(
                dto.ToEmail,
                "TEST",
                "<h1>HELLO</h1>"
            );

            return Ok("Email sent");
        }
        catch (Exception ex)
        {
            Console.WriteLine("💥 CONTROLLER ERROR:");
            Console.WriteLine(ex.ToString());

            return Problem(ex.ToString());
        }
    }
}