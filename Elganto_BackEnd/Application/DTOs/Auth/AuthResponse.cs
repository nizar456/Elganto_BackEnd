namespace Elganto_BackEnd.Application.DTOs.Auth;

/// <summary>
/// DTO for authentication response.
/// </summary>
public class AuthResponse
{
    /// <summary>
    /// Indicates whether the operation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Response message (error message or success message).
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// User ID (if successful).
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// User's email (if successful).
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// JWT token (if login successful).
    /// </summary>
    public string? Token { get; set; }

    /// <summary>
    /// List of errors if any validation failed.
    /// </summary>
    public List<string> Errors { get; set; } = [];
}
