namespace Elganto_BackEnd.Application.Interfaces;

/// <summary>
/// Interface for email sending service.
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Send email asynchronously.
    /// </summary>
    /// <param name="to">Recipient email address.</param>
    /// <param name="subject">Email subject.</param>
    /// <param name="body">Email body (can be HTML).</param>
    Task SendEmailAsync(string to, string subject, string body);

    /// <summary>
    /// Send email verification link to user.
    /// </summary>
    /// <param name="email">User's email address.</param>
    /// <param name="verificationLink">Verification link to include in email.</param>
    Task SendEmailVerificationAsync(string email, string verificationLink);
}
