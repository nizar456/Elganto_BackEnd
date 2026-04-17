using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using Moq;
using Elganto_BackEnd.Application.DTOs.Auth;
using Elganto_BackEnd.Application.Interfaces;
using Elganto_BackEnd.Application.Services;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Infrastructure.Data;

namespace Elganto_BackEnd.Tests.Integration;

/// <summary>
/// Integration tests for authentication flow with in-memory database.
/// </summary>
public class AuthenticationIntegrationTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IAuthService _authService;
    private readonly Mock<IEmailService> _mockEmailService;

    public AuthenticationIntegrationTests()
    {
        // Setup in-memory database
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new ApplicationDbContext(options);
        _dbContext.Database.EnsureCreated();

        // Setup Identity services
        var services = new ServiceCollection();
        services.AddDbContext<ApplicationDbContext>(opt => opt.UseInMemoryDatabase("test"));
        services.AddIdentity<User, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        var serviceProvider = services.BuildServiceProvider();

        _userManager = serviceProvider.GetRequiredService<UserManager<User>>();
        _signInManager = serviceProvider.GetRequiredService<SignInManager<User>>();

        // Setup mock services
        _mockEmailService = new Mock<IEmailService>();
        var mockConfig = new Mock<IConfiguration>();
        var mockLogger = new Mock<ILogger<AuthService>>();

        var mockJwtSection = new Mock<IConfigurationSection>();
        mockJwtSection.Setup(x => x["Key"]).Returns("test-key-minimum-32-characters-long");
        mockJwtSection.Setup(x => x["Issuer"]).Returns("test-issuer");
        mockJwtSection.Setup(x => x["Audience"]).Returns("test-audience");
        mockJwtSection.Setup(x => x["ExpirationMinutes"]).Returns("60");
        mockConfig.Setup(x => x.GetSection("Jwt")).Returns(mockJwtSection.Object);

        _authService = new AuthService(_userManager, _signInManager, _mockEmailService.Object, mockConfig.Object, mockLogger.Object);
    }

    [Fact]
    public async Task FullAuthenticationFlow_RegisterVerifyLogin_ShouldSucceed()
    {
        // Step 1: Register user
        var signUpRequest = new SignUpRequest
        {
            Email = "integration@test.com",
            Password = "IntegrationTest123!",
            ConfirmPassword = "IntegrationTest123!",
            FirstName = "Integration",
            LastName = "Test"
        };

        var registerResponse = await _authService.RegisterAsync(signUpRequest, "http://localhost/verify");

        // Assert registration
        Assert.True(registerResponse.Success);
        Assert.NotNull(registerResponse.UserId);
        var userId = registerResponse.UserId.Value;

        // Step 2: Verify email
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(
            await _userManager.FindByIdAsync(userId.ToString()));

        var verifyRequest = new VerifyEmailRequest
        {
            Email = signUpRequest.Email,
            Token = token
        };

        var verifyResponse = await _authService.VerifyEmailAsync(verifyRequest);

        // Assert verification
        Assert.True(verifyResponse.Success);

        // Step 3: Login
        var loginRequest = new LoginRequest
        {
            Email = signUpRequest.Email,
            Password = signUpRequest.Password
        };

        var loginResponse = await _authService.LoginAsync(loginRequest);

        // Assert login
        Assert.True(loginResponse.Success);
        Assert.NotNull(loginResponse.Token);
        Assert.Equal(signUpRequest.Email, loginResponse.Email);
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateUserInDatabase()
    {
        // Arrange
        var request = new SignUpRequest
        {
            Email = "dbtest@test.com",
            Password = "DbTest123!",
            ConfirmPassword = "DbTest123!",
            FirstName = "DB",
            LastName = "Test"
        };

        // Act
        var response = await _authService.RegisterAsync(request, "http://localhost/verify");

        // Assert
        Assert.True(response.Success);

        var user = await _userManager.FindByEmailAsync(request.Email);
        Assert.NotNull(user);
        Assert.Equal(request.FirstName, user.FirstName);
        Assert.Equal(request.LastName, user.LastName);
        Assert.False(user.EmailConfirmed);
    }

    [Fact]
    public async Task LoginAsync_BeforeEmailVerification_ShouldFail()
    {
        // Arrange: Create unverified user
        var user = new User
        {
            Email = "unverified@test.com",
            UserName = "unverified@test.com",
            FirstName = "Unverified",
            LastName = "User",
            EmailConfirmed = false
        };

        await _userManager.CreateAsync(user, "TestPassword123!");

        // Act: Try to login
        var loginRequest = new LoginRequest
        {
            Email = user.Email,
            Password = "TestPassword123!"
        };

        var response = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Please verify your email before logging in.", response.Errors);
    }

    [Fact]
    public async Task DuplicateEmail_ShouldPreventRegistration()
    {
        // Arrange: Create first user
        var request1 = new SignUpRequest
        {
            Email = "duplicate@test.com",
            Password = "Test123!",
            ConfirmPassword = "Test123!",
            FirstName = "First",
            LastName = "User"
        };

        await _authService.RegisterAsync(request1, "http://localhost/verify");

        // Act: Try to register with same email
        var request2 = new SignUpRequest
        {
            Email = "duplicate@test.com",
            Password = "Test123!",
            ConfirmPassword = "Test123!",
            FirstName = "Second",
            LastName = "User"
        };

        var response = await _authService.RegisterAsync(request2, "http://localhost/verify");

        // Assert
        Assert.False(response.Success);
        Assert.Contains("Email is already registered.", response.Errors);
    }

    [Fact]
    public async Task UserModel_ShouldContainAllRequiredFields()
    {
        // Arrange
        var user = new User
        {
            FirstName = "Test",
            LastName = "User",
            Email = "fields@test.com",
            UserName = "fields@test.com",
            Bio = "Test bio",
            ProfilePictureUrl = "http://example.com/pic.jpg",
            PortfolioSlug = "testuser",
            Address = "123 Main St",
            City = "New York",
            Country = "USA",
            PhoneNumber = "+1234567890",
            IsPortfolioPublished = false,
            IsActive = true
        };

        // Act
        await _userManager.CreateAsync(user, "Test123!");
        var savedUser = await _userManager.FindByEmailAsync(user.Email);

        // Assert
        Assert.NotNull(savedUser);
        Assert.Equal(user.FirstName, savedUser.FirstName);
        Assert.Equal(user.LastName, savedUser.LastName);
        Assert.Equal(user.Bio, savedUser.Bio);
        Assert.Equal(user.PortfolioSlug, savedUser.PortfolioSlug);
        Assert.Equal(user.Address, savedUser.Address);
        Assert.Equal(user.City, savedUser.City);
        Assert.Equal(user.Country, savedUser.Country);
        Assert.Equal(user.PhoneNumber, savedUser.PhoneNumber);
    }

    public void Dispose()
    {
        _dbContext?.Dispose();
    }
}
