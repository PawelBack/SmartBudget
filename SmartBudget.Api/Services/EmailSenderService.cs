using System.Net;
using System.Net.Mail;

namespace SmartBudget.Api.Services;

// Sends verification code emails via SMTP
public class EmailSenderService : IEmailSender
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailSenderService> _logger;

    public EmailSenderService(IConfiguration config, ILogger<EmailSenderService> logger)
    {
        _config = config;
        _logger = logger;
    }
    public async Task SendVerificationCodeAsync(string toEmail, string code)
    {
        // Read SMTP settings from configuration
        var host = _config["Smtp:Host"];
        var email = _config["Smtp:Email"];
        var password = _config["Smtp:Password"];
        var post = int.TryParse(_config["Smtp:Port"], out var p) ? p : 587;

        // If SMTP not configured, log the code and skip sending
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("SMTP is not configured. Verification code for {Email}: {Code}", toEmail, code);
            return;
        }

        using var client = new SmtpClient(host, post)
        {
            Credentials = new NetworkCredential(email, password),
            EnableSsl = true
        };

        var mail = new MailMessage(email!, toEmail, "SmartBudget Verification Code", $"Your verification code: {code}");
        await client.SendMailAsync(mail); 
    }
}