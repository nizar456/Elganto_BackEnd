using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Elganto_BackEnd.Domain.Entities;
using Elganto_BackEnd.Infrastructure.Data;
using Elganto_BackEnd.Application.Interfaces;
using Elganto_BackEnd.Application.Services;
using Elganto_BackEnd.Infrastructure.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// DATABASE CONFIGURATION
// ============================================================================
// TODO: Switch connection string to Azure SQL Database when moving to production
// Replace appsettings.json ConnectionStrings:DefaultConnection with Azure connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ============================================================================
// ASP.NET CORE IDENTITY CONFIGURATION
// ============================================================================
builder.Services.AddIdentity<User, IdentityRole<Guid>>(options =>
{
    // Password requirements
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // Email confirmation
    options.SignIn.RequireConfirmedEmail = true;

    // User lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// ============================================================================
// APPLICATION SERVICES REGISTRATION (DEPENDENCY INJECTION)
// ============================================================================
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// ============================================================================
// JWT AUTHENTICATION CONFIGURATION
// ============================================================================
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = jwtSettings["Key"] ?? "your-secret-key-here-change-in-production-to-use-keyvault-minimum-32-chars";
var issuer = jwtSettings["Issuer"] ?? "eleganto-backend";
var audience = jwtSettings["Audience"] ?? "eleganto-frontend";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
        ClockSkew = TimeSpan.Zero
    };

    // Enable Swagger to work with JWT
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});

// ============================================================================
// CORS CONFIGURATION
// ============================================================================
// Allow Blazor and localhost for development (Scalar & Swagger also need access to schema)
const string blazorOrigin = "https://localhost:5001";
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorDefault", policy =>
    {
        policy.WithOrigins(blazorOrigin, "http://localhost", "https://localhost")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


// ============================================================================
// MVC AND API CONFIGURATION
// ============================================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ============================================================================
// SWAGGER CONFIGURATION WITH JWT DOCUMENTATION
// ============================================================================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Eleganto API",
        Version = "v1.0",
        Description = "Portfolio Management System API",
        Contact = new() { Name = "Eleganto Team", Email = "support@eleganto.com" }
    });

    // Include XML comments for better documentation
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "Elganto_BackEnd.xml");
    if (File.Exists(xmlFile))
        c.IncludeXmlComments(xmlFile);
});

var app = builder.Build();

// ============================================================================
// DATABASE INITIALIZATION (CREATE IF NOT EXISTS)
// ============================================================================
// TODO: Replace with EF Core migrations in production
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

// ============================================================================
// HTTP REQUEST PIPELINE CONFIGURATION
// ============================================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("BlazorDefault");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

