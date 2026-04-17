# Eleganto — Backend Implementation Guide

## Overview

This document describes the implementation of the Eleganto backend authentication system with clean architecture principles.

---

## Architecture

The project follows **Clean Architecture** with clear separation of concerns:

```
Elganto_BackEnd/
├── Domain/                          # Business logic entities
│   └── Entities/
│       └── User.cs                  # User entity with auth & portfolio fields
│
├── Application/                     # Use cases and business rules
│   ├── DTOs/
│   │   └── Auth/                    # Data Transfer Objects
│   │       ├── SignUpRequest.cs
│   │       ├── LoginRequest.cs
│   │       ├── VerifyEmailRequest.cs
│   │       └── AuthResponse.cs
│   ├── Interfaces/                  # Service contracts
│   │   ├── IAuthService.cs
│   │   └── IEmailService.cs
│   └── Services/                    # Business logic implementation
│       └── AuthService.cs
│
├── Infrastructure/                  # External services & data access
│   ├── Data/
│   │   └── ApplicationDbContext.cs  # EF Core DbContext with Identity
│   └── Services/
│       └── EmailService.cs          # Email sending service
│
├── Controllers/
│   └── AuthController.cs            # REST API endpoints
│
└── Program.cs                       # Dependency Injection & Configuration

Elganto_BackEnd.Tests/               # Unit & Integration Tests
├── Unit/
│   └── Services/
│       └── AuthServiceTests.cs
└── Integration/
    └── AuthenticationIntegrationTests.cs
```

---

## Core Features Implemented

### 1. User Authentication with Email Verification

**Endpoints:**
- `POST /api/auth/signup` - Register new user
- `POST /api/auth/verify-email` - Verify email with token
- `POST /api/auth/login` - Login and receive JWT token

**Features:**
- Password hashing using ASP.NET Core Identity
- Email verification before account activation
- JWT token generation for authenticated requests
- Lockout mechanism after failed login attempts

### 2. User Model

The `User` entity extends ASP.NET Core Identity with additional fields:

**Personal Information:**
- FirstName, LastName
- Email (unique)
- PhoneNumber
- Address, City, Country
- Bio (profile description)
- ProfilePictureUrl

**Portfolio Fields:**
- PortfolioSlug (unique, public URL slug)
- IsPortfolioPublished (visibility flag)

**Account Management:**
- CreatedAt, UpdatedAt (timestamps)
- IsActive (soft delete support)
- DeletedAt (soft delete timestamp)

### 3. Email Service

**Implementation:** Uses MailKit with Gmail SMTP

**Current Configuration (Local Development):**
```
Email: sending99email@gmail.com
SMTP Server: smtp.gmail.com:587
```

**Features:**
- HTML email templates
- Email verification link generation
- Configurable email subjects and templates

### 4. Database

**Provider:** SQL Server (Local)
**Default Connection:** `(localdb)\mssqllocaldb`
**Database Name:** `Eleganto_DB`

**Automatic Initialization:** Database is created on first run if it doesn't exist.

---

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Eleganto_DB;Trusted_Connection=true;"
  },
  "Jwt": {
    "Key": "your-secret-key-here-change-in-production-to-use-keyvault-minimum-32-chars",
    "Issuer": "eleganto-backend",
    "Audience": "eleganto-frontend",
    "ExpirationMinutes": 60
  }
}
```

### Password Requirements

- Minimum 8 characters
- Must contain uppercase letter
- Must contain lowercase letter
- Must contain digit
- Must contain special character

### Account Lockout

- 5 failed login attempts locks account
- Lockout duration: 5 minutes

---

## Database Migration (TODO - Future Enhancement)

Currently using `EnsureCreatedAsync()` for local development. When moving to production:

1. Replace with Entity Framework Core Migrations
2. Use Azure SQL Database connection string
3. Store sensitive data in Azure Key Vault

### Future Steps:

```powershell
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

---

## Testing

### Unit Tests

Located in `Elganto_BackEnd.Tests/Unit/Services/AuthServiceTests.cs`

**Tests Included:**
- ✅ RegisterAsync with valid data
- ✅ RegisterAsync with mismatched passwords
- ✅ RegisterAsync with existing email
- ✅ VerifyEmailAsync with valid token
- ✅ VerifyEmailAsync with invalid token
- ✅ LoginAsync with valid credentials
- ✅ LoginAsync with unverified email
- ✅ JWT token generation

### Integration Tests

Located in `Elganto_BackEnd.Tests/Integration/AuthenticationIntegrationTests.cs`

**Tests Included:**
- ✅ Full authentication flow (Register → Verify → Login)
- ✅ User creation in database
- ✅ Email verification requirement
- ✅ Duplicate email prevention
- ✅ User model field validation

**Run Tests:**
```powershell
dotnet test
```

---

## Security Considerations

### Current Implementation (Local Development)
- ✅ Password hashing via Identity
- ✅ Email verification requirement
- ✅ JWT token authentication
- ✅ HTTPS redirection enabled
- ⚠️ Gmail credentials hardcoded (local only)
- ⚠️ JWT key in configuration (needs rotation)

### TODO - Production Implementation

1. **Email Service**
   - [ ] Move to Azure Communication Services or SendGrid
   - [ ] Store credentials in Azure Key Vault
   - [ ] Use environment variables

2. **JWT Configuration**
   - [ ] Store JWT key in Azure Key Vault
   - [ ] Implement token refresh mechanism
   - [ ] Add role-based authorization

3. **Database**
   - [ ] Switch to Azure SQL Database
   - [ ] Enable connection pooling
   - [ ] Configure backups and disaster recovery

4. **CORS Configuration**
   - [ ] Update `AllowedHosts` with specific frontend domain
   - [ ] Remove `AllowAnyOrigin` in production

---

## Running the Application

### Prerequisites
- .NET 10 SDK
- SQL Server LocalDB
- Visual Studio 2026 (or VS Code)

### Setup

1. **Restore NuGet packages:**
   ```powershell
   dotnet restore
   ```

2. **Build solution:**
   ```powershell
   dotnet build
   ```

3. **Run application:**
   ```powershell
   dotnet run
   ```

4. **Database will be created automatically on first run**

### API Testing

**Example: Sign Up**
```bash
POST http://localhost:5000/api/auth/signup
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Example: Login**
```bash
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!"
}
```

---

## Future Enhancements

### Phase 2: Portfolio Management
- [ ] Portfolio CRUD operations
- [ ] Section management (About, Projects, Skills, etc.)
- [ ] Theme customization
- [ ] Public portfolio URL access

### Phase 3: Advanced Features
- [ ] Image upload and storage (Azure Blob Storage)
- [ ] Portfolio publishing workflow
- [ ] Analytics and visitor tracking
- [ ] User notifications

### Phase 4: Platform Scaling
- [ ] Caching strategy (Redis)
- [ ] API rate limiting
- [ ] Search functionality (Elasticsearch)
- [ ] Admin dashboard

---

## Code Quality Standards

This project follows:
- ✅ **SOLID Principles**
- ✅ **Clean Code** practices
- ✅ **Dependency Injection** pattern
- ✅ **Async/Await** for I/O operations
- ✅ **XML Documentation** comments
- ✅ **Unit & Integration Tests**

---

## Troubleshooting

### Database Connection Issues
```
Error: "Connection string 'DefaultConnection' not found."
Solution: Ensure appsettings.json exists with ConnectionStrings section
```

### Email Sending Failures
```
Error: "Authentication failed: Invalid username or password"
Solution: Verify Gmail app-specific password (not your regular password)
```

### Test Failures
```
Run: dotnet test --verbosity detailed
Check test output for specific assertion failures
```

---

## Contributors

- Backend Development: Team
- Architecture: Clean Architecture Pattern
- Testing Framework: xUnit

---

## License

This project is part of the Eleganto SaaS platform.
