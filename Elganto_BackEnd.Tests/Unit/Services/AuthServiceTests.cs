using Moq;
using Xunit;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Elganto_BackEnd.Application.DTOs.Auth;
using Elganto_BackEnd.Application.Interfaces;
using Elganto_BackEnd.Application.Services;
using Elganto_BackEnd.Domain.Entities;

namespace Elganto_BackEnd.Tests.Unit.Services;

/// <summary>
/// Unit tests for AuthService authentication logic.
/// </summary>
public class AuthServiceTests
{
    private readonly Mock<UserManager<User>> _mockUserManager;
    private readonly Mock<SignInManager<User>> _mockSignInManager;
    private readonly Mock<IEmailService> _mockEmailService;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<AuthService>> _mockLogger;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockUserManager = new Mock<UserManager<User>>(
            Mock.Of<IUserStore<User>>(), null, null, null, null, null, null, null, null);
        _mockSignInManager = new Mock<SignInManager<User>>(
            _mockUserManager.Object, Mock.Of<IHttpContextAccessor>(), 
            Mock.Of<IUserClaimsPrincipalFactory<User>>(), null, null, null, null);
        _mockEmailService = new Mock<IEmailService>();
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<AuthService>>();

        // Setup configuration defaults
        var mockJwtSection = new Mock<IConfigurationSection>();
        mockJwtSection.Setup(x => x["Key"]).Returns("test-key-minimum-32-characters-long");
        mockJwtSection.Setup(x => x["Issuer"]).Returns("test-issuer");
        mockJwtSection.Setup(x => x["Audience"]).Returns("test-audience");
        mockJwtSection.Setup(x => x["ExpirationMinutes"]).Returns("60");
        _mockConfiguration.Setup(x => x.GetSection("Jwt")).Returns(mockJwtSection.Object);

        _authService = new AuthService(
            _mockUserManager.Object,
            _mockSignInManager.Object,
            _mockEmailService.Object,
            _mockConfiguration.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        var request = new SignUpRequest
        {
            Email = "test@example.com",
            Password = "TestPassword123!",
            ConfirmPassword = "TestPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = request.Email,
            UserName = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync((User)null!);

        _mockUserManager.Setup(x => x.CreateAsync(It.IsAny<User>(), request.Password))
            .ReturnsAsync(IdentityResult.Success);

        _mockUserManager.Setup(x => x.GenerateEmailConfirmationTokenAsync(It.IsAny<User>()))
            .ReturnsAsync("test-token");

        _mockEmailService.Setup(x => x.SendEmailVerificationAsync(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        // Act
        var response = await _authService.RegisterAsync(request, "http://localhost/verify");

        // Assert
        Assert.True(response.Success);
        Assert.Equal("Registration successful. Please check your email to verify your account.", response.Message);
        Assert.Empty(response.Errors);
        _mockEmailService.Verify(x => x.SendEmailVerificationAsync(request.Email, It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithMismatchedPasswords_ShouldReturnError()
    {
        // Arrange
        var request = new SignUpRequest
        {
            Email = "test@example.com",
            Password = "TestPassword123!",
            ConfirmPassword = "DifferentPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        // Act
        var response = await _authService.RegisterAsync(request, "http://localhost/verify");

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Passwords do not match.", response.Errors);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldReturnError()
    {
        // Arrange
        var request = new SignUpRequest
        {
            Email = "existing@example.com",
            Password = "TestPassword123!",
            ConfirmPassword = "TestPassword123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var existingUser = new User { Email = request.Email };
        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(existingUser);

        // Act
        var response = await _authService.RegisterAsync(request, "http://localhost/verify");

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Email is already registered.", response.Errors);
    }

    [Fact]
    public async Task VerifyEmailAsync_WithValidToken_ShouldReturnSuccess()
    {
        // Arrange
        var request = new VerifyEmailRequest
        {
            Email = "test@example.com",
            Token = "valid-token"
        };

        var user = new User { Email = request.Email, Id = Guid.NewGuid() };
        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _mockUserManager.Setup(x => x.ConfirmEmailAsync(user, request.Token))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var response = await _authService.VerifyEmailAsync(request);

        // Assert
        Assert.True(response.Success);
        Assert.Equal("Email verified successfully. You can now log in.", response.Message);
    }

    [Fact]
    public async Task VerifyEmailAsync_WithInvalidToken_ShouldReturnError()
    {
        // Arrange
        var request = new VerifyEmailRequest
        {
            Email = "test@example.com",
            Token = "invalid-token"
        };

        var user = new User { Email = request.Email, Id = Guid.NewGuid() };
        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _mockUserManager.Setup(x => x.ConfirmEmailAsync(user, request.Token))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Invalid token" }));

        // Act
        var response = await _authService.VerifyEmailAsync(request);

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Invalid token", response.Errors);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "TestPassword123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            EmailConfirmed = true
        };

        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _mockSignInManager.Setup(x => x.CheckPasswordSignInAsync(user, request.Password, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        // Act
        var response = await _authService.LoginAsync(request);

        // Assert
        Assert.True(response.Success);
        Assert.NotNull(response.Token);
        Assert.Equal("Login successful.", response.Message);
    }

    [Fact]
    public async Task LoginAsync_WithUnverifiedEmail_ShouldReturnError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "TestPassword123!"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            EmailConfirmed = false
        };

        _mockUserManager.Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        // Act
        var response = await _authService.LoginAsync(request);

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Please verify your email before logging in.", response.Errors);
    }

    [Fact]
    public void GenerateJwtToken_ShouldReturnValidToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "test@example.com";

        // Act
        var token = _authService.GenerateJwtToken(userId, email);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
    }
}
