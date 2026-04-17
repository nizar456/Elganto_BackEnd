using Microsoft.AspNetCore.Mvc;
using Elganto_BackEnd.Application.DTOs.Auth;
using Elganto_BackEnd.Application.Interfaces;

namespace Elganto_BackEnd.Controllers;

/// <summary>
/// Authentication controller handling user registration, login, and email verification.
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
    /// </summary>
    /// <param name="request">Sign-up request with user details.</param>
    /// <returns>Auth response with user ID and message.</returns>
    [HttpPost("signup")]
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
    /// </summary>
    /// <param name="email">User's email address.</param>
    /// <param name="token">Email verification token.</param>
    /// <returns>Redirect to verification result page.</returns>
    [HttpGet("verify-email")]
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
    /// Verify user email address using token sent via email (POST request for API clients).
    /// </summary>
    /// <param name="request">Email verification request.</param>
    /// <returns>Auth response confirming email verification.</returns>
    [HttpPost("verify-email")]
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
    /// Login user and return JWT token.
    /// </summary>
    /// <param name="request">Login request with email and password.</param>
    /// <returns>Auth response with JWT token.</returns>
    [HttpPost("login")]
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
