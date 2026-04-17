using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Elganto_BackEnd.Application.DTOs.Auth;
using Elganto_BackEnd.Application.Interfaces;
using Elganto_BackEnd.Domain.Entities;

namespace Elganto_BackEnd.Application.Services;

/// <summary>
/// Authentication service implementation handling user registration, login, and JWT token generation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(SignUpRequest request, string callbackUrl)
    {
        var response = new AuthResponse();

        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(request.Email) || 
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName))
            {
                response.Errors.Add("All fields are required.");
                return response;
            }

            if (request.Password != request.ConfirmPassword)
            {
                response.Errors.Add("Passwords do not match.");
                return response;
            }

            // Check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                response.Errors.Add("Email is already registered.");
                return response;
            }

            // Create new user
            var user = new User
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                response.Errors.AddRange(result.Errors.Select(e => e.Description));
                return response;
            }

            // Generate email verification token
            var token = await GenerateEmailVerificationTokenAsync(user.Id);

            // Send verification email
            var verificationLink = $"{callbackUrl}?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}";
            await _emailService.SendEmailVerificationAsync(user.Email, verificationLink);

            response.Success = true;
            response.Message = "Registration successful. Please check your email to verify your account.";
            response.UserId = user.Id;
            response.Email = user.Email;

            _logger.LogInformation($"User {user.Email} registered successfully.");

            return response;
        }
        catch (Exception ex)
        {
            response.Message = "An error occurred during registration.";
            response.Errors.Add(ex.Message);
            _logger.LogError($"Registration error: {ex.Message}");
            return response;
        }
    }

    public async Task<AuthResponse> VerifyEmailAsync(VerifyEmailRequest request)
    {
        var response = new AuthResponse();

        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                response.Errors.Add("User not found.");
                return response;
            }

            var result = await _userManager.ConfirmEmailAsync(user, request.Token);

            if (!result.Succeeded)
            {
                response.Errors.AddRange(result.Errors.Select(e => e.Description));
                response.Message = "Email verification failed.";
                return response;
            }

            response.Success = true;
            response.Message = "Email verified successfully. You can now log in.";
            response.UserId = user.Id;
            response.Email = user.Email;

            _logger.LogInformation($"User {user.Email} verified email successfully.");

            return response;
        }
        catch (Exception ex)
        {
            response.Message = "An error occurred during email verification.";
            response.Errors.Add(ex.Message);
            _logger.LogError($"Email verification error: {ex.Message}");
            return response;
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var response = new AuthResponse();

        try
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                response.Errors.Add("Invalid email or password.");
                return response;
            }

            // Check if email is verified
            if (!user.EmailConfirmed)
            {
                response.Errors.Add("Please verify your email before logging in.");
                return response;
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

            if (!result.Succeeded)
            {
                response.Errors.Add("Invalid email or password.");
                return response;
            }

            var token = GenerateJwtToken(user.Id, user.Email!);

            response.Success = true;
            response.Message = "Login successful.";
            response.UserId = user.Id;
            response.Email = user.Email;
            response.Token = token;

            _logger.LogInformation($"User {user.Email} logged in successfully.");

            return response;
        }
        catch (Exception ex)
        {
            response.Message = "An error occurred during login.";
            response.Errors.Add(ex.Message);
            _logger.LogError($"Login error: {ex.Message}");
            return response;
        }
    }

    public async Task<string> GenerateEmailVerificationTokenAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new InvalidOperationException("User not found.");

        return await _userManager.GenerateEmailConfirmationTokenAsync(user);
    }

    public string GenerateJwtToken(Guid userId, string email)
    {
        // TODO: Move to environment variables or Azure Key Vault when switching to online DB
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = jwtSettings["Key"] ?? "your-secret-key-here-change-in-production-to-use-keyvault";
        var issuer = jwtSettings["Issuer"] ?? "eleganto-backend";
        var audience = jwtSettings["Audience"] ?? "eleganto-frontend";
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "60");

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim("sub", userId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
