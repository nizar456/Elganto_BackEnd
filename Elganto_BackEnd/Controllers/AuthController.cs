using Microsoft.AspNetCore.Mvc;
using Elganto_BackEnd.Application.DTOs.Auth;
using Elganto_BackEnd.Application.Interfaces;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Authentication controller handling user registration, login, and email verification.
/// No JWT required for these endpoints (public endpoints).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account.
    /// Password must contain at least 8 characters, uppercase, lowercase, digit, and special character.
    /// </summary>
    /// <param name="request">Sign-up request with user details</param>
    /// <returns>Auth response with user ID</returns>
    /// <response code="200">Registration successful - check email for verification</response>
    /// <response code="400">Validation error or email already registered</response>
    /// <example>
    /// <code>
    /// POST /api/auth/signup
    /// Content-Type: application/json
    /// 
    /// {
    ///   "email": "john@example.com",
    ///   "password": "SecurePass123!",
    ///   "confirmPassword": "SecurePass123!",
    ///   "firstName": "John",
    ///   "lastName": "Doe"
    /// }
    /// </code>
    /// </example>
    [HttpPost("signup")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SignUp([FromBody] SignUpRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Build callback URL for email verification
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var callbackUrl = $"{baseUrl}/api/auth/verify-email";

        var response = await _authService.RegisterAsync(request, callbackUrl);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    /// <summary>
    /// Verify user email address using token sent via email (GET request for email links).
    /// Used when user clicks verification link in email.
    /// </summary>
    /// <param name="email">User's email address</param>
    /// <param name="token">Email verification token from email link</param>
    /// <returns>HTML page with verification result</returns>
    /// <response code="200">Email verified successfully</response>
    /// <response code="400">Email and token are required</response>
    [HttpGet("verify-email")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmailGet([FromQuery] string email, [FromQuery] string token)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return BadRequest("Email and token are required.");

        var request = new VerifyEmailRequest
        {
            Email = email,
            Token = token
        };

        var response = await _authService.VerifyEmailAsync(request);

        if (!response.Success)
        {
            // Return HTML error page
            return Content($"""
                <html>
                <head><title>Email Verification Failed</title></head>
                <body style="font-family: Arial, sans-serif; text-align: center; padding: 50px;">
                    <h1 style="color: red;">❌ Email Verification Failed</h1>
                    <p>{response.Message}</p>
                    <ul style="text-align: left; display: inline-block;">
                        {string.Join("", response.Errors.Select(e => $"<li>{e}</li>"))}
                    </ul>
                    <p><a href="/">Go back home</a></p>
                </body>
                </html>
                """, "text/html");
        }

        // Return HTML success page
        return Content("""
            <html>
            <head><title>Email Verified Successfully</title></head>
            <body style="font-family: Arial, sans-serif; text-align: center; padding: 50px;">
                <h1 style="color: green;">✅ Email Verified Successfully!</h1>
                <p>Your email has been verified. You can now log in.</p>
                <p><a href="/">Go to login</a></p>
            </body>
            </html>
            """, "text/html");
    }

    /// <summary>
    /// Verify user email address using token (POST request for API clients).
    /// </summary>
    /// <param name="request">Email and verification token</param>
    /// <returns>Auth response confirming verification</returns>
    /// <response code="200">Email verified successfully</response>
    /// <response code="400">Verification failed</response>
    /// <example>
    /// <code>
    /// POST /api/auth/verify-email
    /// Content-Type: application/json
    /// 
    /// {
    ///   "email": "john@example.com",
    ///   "token": "CfDJ8NL3K4mH5vL9p2R3s4T5u6V7w8X9y0Z1a2B3C4D5E6F7G8H9I0J1K2L3M4"
    /// }
    /// </code>
    /// </example>
    [HttpPost("verify-email")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _authService.VerifyEmailAsync(request);

        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    /// <summary>
    /// Authenticate user and return JWT token.
    /// Email must be verified before login is allowed.
    /// </summary>
    /// <param name="request">Login credentials (email and password)</param>
    /// <returns>Auth response with JWT token</returns>
    /// <response code="200">Login successful - JWT token returned</response>
    /// <response code="401">Invalid credentials or email not verified</response>
    /// <example>
    /// <code>
    /// POST /api/auth/login
    /// Content-Type: application/json
    /// 
    /// {
    ///   "email": "john@example.com",
    ///   "password": "SecurePass123!"
    /// }
    /// 
    /// Response:
    /// {
    ///   "success": true,
    ///   "message": "Login successful.",
    ///   "userId": "550e8400-e29b-41d4-a716-446655440000",
    ///   "email": "john@example.com",
    ///   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    ///   "errors": []
    /// }
    /// </code>
    /// </example>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _authService.LoginAsync(request);

        if (!response.Success)
            return Unauthorized(response);

        return Ok(response);
    }
}
