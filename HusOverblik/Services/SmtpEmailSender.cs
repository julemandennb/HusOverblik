
using HusOverblik.Data;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MimeKit;

namespace HusOverblik.Services;

public class SmtpSettings
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 1025;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public bool EnableSsl { get; set; }
    public string FromEmail { get; set; } = "noreply@husoverblik.local";
    public string FromName { get; set; } = "HusOverblik";
}

public class SmtpEmailSender(
    IOptions<SmtpSettings> options,
    ILogger<SmtpEmailSender> logger)
    : IEmailSender<ApplicationUser>
{
    private readonly SmtpSettings _settings = options.Value;

    public async Task SendConfirmationLinkAsync(
        ApplicationUser user, string email, string confirmationLink)
    {
        await SendEmailAsync(
            email,
            "Confirm your HusOverblik account",
            $"<p>Welcome to HusOverblik!</p><p><a href=\"{confirmationLink}\">Confirm your email</a></p>");
    }

    public async Task SendPasswordResetLinkAsync(
        ApplicationUser user, string email, string resetLink)
    {
        await SendEmailAsync(
            email,
            "Reset your HusOverblik password",
            $"<p><a href=\"{resetLink}\">Reset your password</a></p>");
    }

    public async Task SendPasswordResetCodeAsync(
        ApplicationUser user, string email, string resetCode)
    {
        await SendEmailAsync(
            email,
            "Your HusOverblik password reset code",
            $"<p>Your password reset code is: <strong>{resetCode}</strong></p>");
    }

    private async Task SendEmailAsync(
        string recipient, string subject, string htmlBody)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            _settings.FromName, _settings.FromEmail));

        message.To.Add(MailboxAddress.Parse(recipient));
        message.Subject = subject;

        message.Body = new BodyBuilder
        {
            HtmlBody = htmlBody
        }.ToMessageBody();

        using var client = new SmtpClient();

        var socketOptions = _settings.EnableSsl
            ? SecureSocketOptions.StartTls
            : SecureSocketOptions.None;

        await client.ConnectAsync(
            _settings.Host,
            _settings.Port,
            socketOptions);

        if (!string.IsNullOrWhiteSpace(_settings.Username))
        {
            await client.AuthenticateAsync(
                _settings.Username,
                _settings.Password);
        }

        await client.SendAsync(message);
        await client.DisconnectAsync(true);

        logger.LogInformation(
            "Email sent to {Recipient} with subject {Subject}",
            recipient, subject);
    }
}
