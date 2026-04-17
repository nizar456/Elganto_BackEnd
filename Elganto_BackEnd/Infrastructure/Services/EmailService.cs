using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Elganto_BackEnd.Application.Interfaces;

namespace Elganto_BackEnd.Infrastructure.Services;

/// <summary>
/// Email service implementation using MailKit for SMTP.
/// Configured to use Gmail SMTP server.
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    // Gmail SMTP Configuration
    // TODO: Future Enhancement - Switch to Azure Communication Services or SendGrid for production
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            // TODO: Replace with environment variables or Azure Key Vault when moving to online DB
            var senderEmail = "sending99email@gmail.com";
            var senderPassword = _configuration["ApiSettings:SecretKey"];

            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(senderEmail));
            email.To.Add(MailboxAddress.Parse(to));
            email.Subject = subject;
            email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = body };

            using (var smtp = new SmtpClient())
            {
                // TODO: Configure SSL/TLS settings when switching to production
                await smtp.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(senderEmail, senderPassword);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }

            _logger.LogInformation($"Email sent successfully to {to}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error sending email to {to}: {ex.Message}");
            throw;
        }
    }

    public async Task SendEmailVerificationAsync(string email, string verificationLink)
    {
        var subject = "Eleganto - Verify Your Email Address";
        var body = $@"
            <h2>Welcome to Eleganto!</h2>
            <p>Thank you for signing up. Please verify your email address by clicking the link below:</p>
            <p><a href='{verificationLink}'>Verify Email Address</a></p>
            <p>This link will expire in 24 hours.</p>
            <p>If you didn't sign up for this account, please ignore this email.</p>
            <br />
            <p>Best regards,<br />Eleganto Team</p>";

        await SendEmailAsync(email, subject, body);
    }
}
