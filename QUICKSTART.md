# Eleganto Backend — Quick Start Guide

## 🚀 Get Started in 5 Minutes

### Prerequisites
- .NET 10 SDK installed
- SQL Server LocalDB (included with Visual Studio)
- Visual Studio 2026 or VS Code

### Step 1: Clone & Open
```bash
git clone https://github.com/nizar456/Elganto_BackEnd.git
cd Elganto_BackEnd
```

Open `Elganto_BackEnd.sln` in Visual Studio.

### Step 2: Restore & Build
```bash
dotnet restore
dotnet build
```

### Step 3: Run the Application
```bash
dotnet run
```

The API will start at: **https://localhost:5000** (or **http://localhost:5001** depending on your launchSettings.json)

> **Database is created automatically on first run!** No manual setup needed.

---

## 📋 Test the API

### 1. Sign Up (Register New User)

**Request:**
```bash
POST https://localhost:5000/api/auth/signup
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "MySecurePass123!",
  "confirmPassword": "MySecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful. Please check your email to verify your account.",
  "userId": "guid-here",
  "email": "john@example.com",
  "token": null,
  "errors": []
}
```

> **Note:** Verification email will be sent to `sending99email@gmail.com` inbox (not the user's email address in local mode).

---

### 2. Verify Email

**Step 1:** Get verification token (in real scenario, would be in email link)
```bash
# Use the token that would be in the email verification link
# Token example: email=john@example.com&token=[verification-token]
```

**Step 2:** Verify
```bash
POST https://localhost:5000/api/auth/verify-email
Content-Type: application/json

{
  "email": "john@example.com",
  "token": "[token-from-email]"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Email verified successfully. You can now log in.",
  "userId": "guid-here",
  "email": "john@example.com",
  "errors": []
}
```

---

### 3. Login

**Request:**
```bash
POST https://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "MySecurePass123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful.",
  "userId": "guid-here",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "errors": []
}
```

> **Save the JWT token** — use it for authenticated requests:
> ```
> Authorization: Bearer {token}
> ```

---

## 🧪 Run Tests

### Unit Tests
```bash
dotnet test Elganto_BackEnd.Tests --filter "AuthServiceTests"
```

### Integration Tests
```bash
dotnet test Elganto_BackEnd.Tests --filter "AuthenticationIntegrationTests"
```

### Run All Tests
```bash
dotnet test
```

---

## 📊 Database

### View Database
**SQL Server Object Explorer in Visual Studio:**
1. View → SQL Server Object Explorer
2. Expand: `(localdb)\mssqllocaldb`
3. Find: `Eleganto_DB`

**Or use Azure Data Studio:**
- Server: `(localdb)\mssqllocaldb`
- Database: `Eleganto_DB`

### Tables Created
- `AspNetUsers` — User accounts (extended with portfolio fields)
- `AspNetRoles` — User roles (for future role-based access)
- `AspNetUserClaims` — User claims
- `AspNetUserLogins` — External logins
- And other Identity tables...

---

## 📁 Project Structure

```
Elganto_BackEnd/
├── Domain/                 # Entities (User, etc.)
├── Application/            # Services, DTOs, Interfaces
├── Infrastructure/         # Database, Email Service
└── Controllers/            # REST API endpoints

Elganto_BackEnd.Tests/
├── Unit/                   # Unit tests
└── Integration/            # Integration tests
```

---

## 🔧 Configuration

### appsettings.json
- **Database Connection:** LocalSQL Server
- **JWT Secret:** Change before production!
- **Email:** Using Gmail (local only)

### Password Requirements
- Minimum 8 characters
- Must contain: Uppercase, Lowercase, Digit, Special Character

### Examples
- ✅ Valid: `SecurePass123!`, `MyPassword@2024`
- ❌ Invalid: `password`, `12345678`, `Password123`

---

## 🆘 Troubleshooting

### "Connection string not found"
- Ensure `appsettings.json` exists in project root
- Check for typos in connection string

### "Database creation failed"
- Delete `(localdb)\mssqllocaldb` database manually and retry
- Or stop the app and delete the `.mdf` file

### "Email not sending"
- Local mode sends verification links (not actual emails)
- Verify `EmailService.cs` is configured correctly

### "Tests not running"
- Rebuild solution: `dotnet clean && dotnet build`
- Ensure test project references main project

---

## 📚 Documentation

- **IMPLEMENTATION.md** — Detailed architecture and features
- **DATABASE_MIGRATION_GUIDE.md** — Guide to migrate to Azure SQL
- **README.md** — Project overview

---

## 🔐 Security Notes

### Current (Local Development)
- ✅ Passwords hashed
- ✅ Email verification required
- ✅ JWT tokens
- ⚠️ Gmail credentials visible in code (local only)
- ⚠️ JWT secret in plain config (needs Key Vault)

### Production TODO
- Move credentials to Azure Key Vault
- Switch email service to Azure Communication Services
- Update CORS to specific domain
- Enable HTTPS only
- Implement refresh tokens
- Add rate limiting

---

## 📝 Next Steps

1. ✅ Authentication system implemented
2. 📋 TODO: Portfolio CRUD endpoints
3. 📋 TODO: Image upload service
4. 📋 TODO: Portfolio publishing workflow
5. 📋 TODO: Analytics and tracking
6. 📋 TODO: Admin dashboard

---

## 🤝 Contributing

When adding new features:
1. Follow clean architecture pattern
2. Add unit & integration tests
3. Document with XML comments
4. Update relevant README sections

---

## 📞 Support

For issues or questions:
1. Check the documentation files
2. Review test examples for usage patterns
3. Check GitHub issues

---

## 🎉 You're All Set!

Your Eleganto backend is ready to go!

**Happy coding!** 🚀
