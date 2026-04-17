using Elganto_BackEnd.Application.DTOs.Auth;

namespace Elganto_BackEnd.Application.Interfaces;

/// <summary>
/// Interface for authentication service handling user registration, login, and email verification.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Register a new user with email verification.
    /// </summary>
    /// <param name="request">Sign-up request with user details.</param>
    /// <param name="callbackUrl">URL for email verification callback.</param>
    Task<AuthResponse> RegisterAsync(SignUpRequest request, string callbackUrl);

    /// <summary>
    /// Verify user's email address.
    /// </summary>
    /// <param name="request">Verification request with email and token.</param>
    Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest request);

    /// <summary>
    /// Authenticate user and return JWT token.
    /// </summary>
    /// <param name="request">Login request with email and password.</param>
    Task<AuthResponse> LoginAsync(LoginRequest request);

    /// <summary>
    /// Generate email verification token.
    /// </summary>
    /// <param name="userId">User ID.</param>
    Task<string> GenerateEmailVerificationTokenAsync(Guid userId);

    /// <summary>
    /// Generate JWT token for authenticated user.
    /// </summary>
    /// <param name="userId">User ID.</param>
    /// <param name="email">User email.</param>
    string GenerateJwtToken(Guid userId, string email);
}
