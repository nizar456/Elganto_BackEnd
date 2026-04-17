namespace Elganto_BackEnd.Application.DTOs.Auth;

/// <summary>
/// DTO for email verification request.
/// </summary>
public class VerifyEmailRequest
{
    /// <summary>
    /// User's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Email verification token (sent via email).
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
