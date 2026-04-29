using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Atmo.Api.Services;

public class SendGridEmailSender : IEmailSender
{
    private readonly SendGridOptions _opt;

    public SendGridEmailSender(IOptions<SendGridOptions> opt)
    {
        _opt = opt.Value;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlContent, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_opt.ApiKey))
            throw new InvalidOperationException("SendGrid ApiKey is empty. Set SendGrid:ApiKey in configuration.");

        var client = new SendGridClient(_opt.ApiKey);

        var from = new EmailAddress(_opt.FromEmail, _opt.FromName);
        var to = new EmailAddress(toEmail);

        var msg = MailHelper.CreateSingleEmail(
            from: from,
            to: to,
            subject: subject,
            plainTextContent: null,
            htmlContent: htmlContent
        );

        var resp = await client.SendEmailAsync(msg, ct);

        if ((int)resp.StatusCode >= 400)
        {
            var body = await resp.Body.ReadAsStringAsync(ct);
            throw new InvalidOperationException($"SendGrid error: {(int)resp.StatusCode} {resp.StatusCode}. Body: {body}");
        }
    }
}
