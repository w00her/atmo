using SendGrid;
using SendGrid.Helpers.Mail;

namespace Atmo.Api.Services;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string html);
}

public sealed class SendGridEmailService : IEmailService
{
    private readonly IConfiguration _config;

    public SendGridEmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendAsync(string toEmail, string subject, string html)
    {
        var apiKey = _config["SendGrid:ApiKey"];
        var fromEmail = _config["SendGrid:FromEmail"];
        var fromName = _config["SendGrid:FromName"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("SendGrid:ApiKey is missing. Put it in appsettings.Development.json (NOT in git).");

        if (string.IsNullOrWhiteSpace(fromEmail))
            throw new InvalidOperationException("SendGrid:FromEmail is missing in appsettings.json.");

        var client = new SendGridClient(apiKey);

        var from = new EmailAddress(fromEmail, string.IsNullOrWhiteSpace(fromName) ? null : fromName);
        var to = new EmailAddress(toEmail);

        var msg = MailHelper.CreateSingleEmail(
            from,
            to,
            subject,
            plainTextContent: null,
            htmlContent: html
        );

        var response = await client.SendEmailAsync(msg);

        if ((int)response.StatusCode >= 400)
        {
            var body = await response.Body.ReadAsStringAsync();
            throw new InvalidOperationException($"SendGrid failed: {(int)response.StatusCode} {response.StatusCode}. Body: {body}");
        }
    }
}
