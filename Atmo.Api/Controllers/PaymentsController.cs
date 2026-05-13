using System.Text;
using System.Text.Json;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Atmo.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private const string PublicKey =
        "sandbox_i39296644544";

    private const string PrivateKey =
        "sandbox_i39296644544";

    [HttpPost("create")]
    public IActionResult CreatePayment(
        [FromBody] CreatePaymentRequest request)
    {
        var payload = new
        {
            public_key = PublicKey,
            version = "3",
            action = "pay",
            amount = request.Amount,
            currency = "UAH",
            description = request.Description,
            order_id = request.OrderId,
            sandbox = "1",
            server_url =
                "https://api-test.atmo.co.ua/api/payments/callback",
            result_url =
                "https://atmo.co.ua/payment-success"
        };

        var json = JsonSerializer.Serialize(payload);

        var data = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(json));

        var signature = GenerateSignature(data);

        return Ok(new
        {
            data,
            signature
        });
    }

    [HttpPost("callback")]
    public async Task<IActionResult> Callback()
    {
        using var reader =
            new StreamReader(Request.Body);

        var body = await reader.ReadToEndAsync();

        Console.WriteLine(body);

        return Ok();
    }

    private static string GenerateSignature(
        string data)
    {
        var signatureString =
            PrivateKey + data + PrivateKey;

        using var sha1 =
            System.Security.Cryptography.SHA1.Create();

        var hash =
            sha1.ComputeHash(
                Encoding.UTF8.GetBytes(signatureString));

        return Convert.ToBase64String(hash);
    }
}