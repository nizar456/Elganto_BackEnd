namespace Elganto_BackEnd.Application.DTOs.Auth;

/// <summary>
/// DTO for user sign-up request.
/// </summary>
public class SignUpRequest
{
    /// <summary>
    /// User's email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's password (minimum 8 characters).
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Confirm password field for validation.
    /// </summary>
    public string ConfirmPassword { get; set; } = string.Empty;

    /// <summary>
    /// User's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;
}
