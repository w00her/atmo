using Atmo.Api.Services;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

public class SendGridEmailSender : IEmailSender
{
    private readonly SendGridOptions _options;

    public SendGridEmailSender(IOptions<SendGridOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendAsync(string toEmail, string subject, string htmlContent, CancellationToken ct = default)
    {
        Console.WriteLine("🔥 SEND EMAIL START");
        Console.WriteLine("TO: " + toEmail);
        Console.WriteLine("API KEY: " + (_options.ApiKey ?? "NULL"));
        Console.WriteLine("FROM: " + _options.FromEmail);

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new Exception("❌ SendGrid API KEY IS EMPTY");

        if (string.IsNullOrWhiteSpace(_options.FromEmail))
            throw new Exception("❌ FromEmail IS EMPTY");

        try
        {
            var client = new SendGridClient(_options.ApiKey);

            var msg = new SendGridMessage
            {
                From = new EmailAddress(_options.FromEmail, _options.FromName ?? "Atmo"),
                Subject = subject,
                HtmlContent = htmlContent,
                PlainTextContent = htmlContent
            };

            msg.AddTo(new EmailAddress(toEmail));

            var response = await client.SendEmailAsync(msg, ct);

            var body = await response.Body.ReadAsStringAsync();

            Console.WriteLine("STATUS: " + response.StatusCode);
            Console.WriteLine("BODY: " + body);

            if ((int)response.StatusCode >= 400)
                throw new Exception("❌ SendGrid ERROR: " + body);
        }
        catch (Exception ex)
        {
            Console.WriteLine("💥 EMAIL ERROR:");
            Console.WriteLine(ex.ToString());
            throw;
        }
    }
}