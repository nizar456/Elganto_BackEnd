# 🎯 QUICK START - See It All Working

## 30-Second Setup

### Step 1: Start the Application
```powershell
cd Elganto_BackEnd
dotnet run
```

Wait for output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7240
      Now listening on: http://localhost:5203
```

### Step 2: Open Swagger UI
```
http://localhost:5203/swagger
```

### Step 3: You're Done! 🎉

---

## What You'll See

### Top of Page
```
Eleganto API (v1.0)
Portfolio Management System API
Contact: Eleganto Team
              [🟢 Authorize]  ← Click this to add JWT token
```

### All Endpoints Listed
```
▼ auth-controller
  ├─ POST /api/auth/signup
  ├─ POST /api/auth/login
  ├─ GET  /api/auth/verify-email
  └─ POST /api/auth/verify-email

▼ portfolios-controller (🔒 = JWT Required)
  ├─ POST /api/portfolios 🔒
  ├─ GET  /api/portfolios/{id} 🔒
  ├─ GET  /api/portfolios/user/{userId} 🔒
  ├─ PUT  /api/portfolios/{id}/publish 🔒
  └─ DELETE /api/portfolios/{id} 🔒

...and 15+ more endpoints
```

---

## 5-Minute Test Workflow

### 1. **Register User** (2 min)
```
Endpoint: POST /api/auth/signup

Click: Try it out
Enter:
{
  "email": "test@example.com",
  "password": "TestPass123!",
  "confirmPassword": "TestPass123!",
  "firstName": "John",
  "lastName": "Doe"
}

Click: Execute
See: 200 OK response with userId
```

### 2. **Verify Email** (1 min)
```
Check email inbox for verification link

In real app: Click link
In test: You can skip this step
```

### 3. **Login** (1 min)
```
Endpoint: POST /api/auth/login

Click: Try it out
Enter:
{
  "email": "test@example.com",
  "password": "TestPass123!"
}

Click: Execute
See: 200 OK with JWT token
Copy: The long token string
```

### 4. **Authorize in Swagger** (1 min)
```
Click: Green "Authorize" button (top-right)

In dialog, enter:
Bearer {paste your token here}

Click: Authorize
Click: Close
```

### 5. **Test Protected Endpoint** (1 min)
```
Endpoint: POST /api/portfolios

Click: Try it out
Enter:
{
  "userId": "{copy userId from signup response}"
}

Click: Execute
See: 201 Created - Portfolio created!

Your JWT token was automatically included! ✓
```

---

## What Each Part Shows

### Request Panel (Left)
```
Parameter fields to fill in
Request body editor
Execute button
```

### Response Panel (Right)
```
Status code (200, 201, 400, 401, etc.)
Response headers
Response body (formatted JSON)
```

---

## Headers Visible

### In Request
```
Authorization: Bearer {your_jwt_token}
Content-Type: application/json
```

### In Response
```
Content-Type: application/json; charset=utf-8
Date: Mon, 15 Jan 2024 10:30:00 GMT
Server: Microsoft-IIS/10.0
```

---

## Copy Curl Command

After executing a request:

1. Scroll down
2. Find **Curl** section
3. Copy the full command
4. Paste in terminal
5. Works immediately!

Example:
```bash
curl -X POST "https://localhost:7240/api/portfolios" \
  -H "accept: text/plain" \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d "{\"userId\":\"550e8400-e29b-41d4-a716-446655440000\"}"
```

---

## Explore All Features

### Authentication
- [ ] POST /api/auth/signup - Register
- [ ] POST /api/auth/login - Get JWT
- [ ] GET /api/auth/verify-email - Verify email

### Portfolios
- [ ] POST /api/portfolios - Create
- [ ] GET /api/portfolios/{id} - Get one
- [ ] GET /api/portfolios/user/{userId} - Get user's
- [ ] PUT /api/portfolios/{id}/publish - Publish
- [ ] DELETE /api/portfolios/{id} - Delete

### Profile
- [ ] GET /api/portfolios/{id}/profile - Get profile
- [ ] PUT /api/portfolios/{id}/profile - Update profile

### Theme
- [ ] GET /api/portfolios/{id}/theme - Get theme
- [ ] PUT /api/portfolios/{id}/theme - Update theme

### Sections
- [ ] POST /api/portfolios/{id}/sections - Create section
- [ ] GET /api/portfolios/{id}/sections - List sections
- [ ] PUT /api/portfolios/{id}/sections/{sectionId} - Update
- [ ] DELETE /api/portfolios/{id}/sections/{sectionId} - Delete

### Section Items
- [ ] POST /api/portfolios/{id}/sections/{sectionId}/items - Create item
- [ ] GET /api/portfolios/{id}/sections/{sectionId}/items - List items
- [ ] PUT /api/portfolios/{id}/sections/{sectionId}/items/{itemId} - Update
- [ ] DELETE /api/portfolios/{id}/sections/{sectionId}/items/{itemId} - Delete

### Media
- [ ] POST /api/portfolios/{id}/media - Upload media
- [ ] GET /api/portfolios/{id}/media - List media
- [ ] DELETE /api/portfolios/{id}/media/{mediaId} - Delete media

---

## Common Issues & Solutions

### "Unauthorized 401"
**Problem**: JWT token not included
**Solution**: Click Authorize button, paste token

### "Token expired"
**Problem**: Token is old
**Solution**: Login again with POST /auth/login

### "Portfolio not found"
**Problem**: Wrong portfolio ID
**Solution**: Use ID from portfolio creation response

### "CORS Error"
**Problem**: Wrong origin
**Solution**: Make sure you're on http://localhost:5203 or https://localhost:7240

---

## URL Reference

### Development
```
Swagger UI:        http://localhost:5203/swagger
Scalar UI:         http://localhost:5203/scalar/v1
API Base:          http://localhost:5203/api
OpenAPI Schema:    http://localhost:5203/swagger/v1/swagger.json
```

### HTTPS (Secure)
```
Swagger UI:        https://localhost:7240/swagger
Scalar UI:         https://localhost:7240/scalar/v1
API Base:          https://localhost:7240/api
OpenAPI Schema:    https://localhost:7240/swagger/v1/swagger.json
```

---

## That's It! 🎉

You now have:
- ✅ Full API documentation
- ✅ Interactive testing
- ✅ JWT token management
- ✅ All endpoints working
- ✅ Request/response examples
- ✅ Status codes explained
- ✅ Error handling documented

**Your API is production-ready!**

---

## Next: Build Blazor Frontend

Use the documented APIs to:
1. Create login/register pages
2. Build portfolio editor
3. Add profile management
4. Implement theme customizer
5. Create section manager
6. Add media gallery
7. Build preview page
8. Deploy to production

See: PORTFOLIO_IMPLEMENTATION_COMPLETE.md for Blazor examples

---

## Questions?

1. **How to use JWT?** → Read SWAGGER_DOCUMENTATION.md
2. **What endpoints exist?** → See PORTFOLIO_API_DOCS.md
3. **How to test?** → Use Swagger UI "Try it out"
4. **How to integrate?** → See PORTFOLIO_IMPLEMENTATION_COMPLETE.md
5. **How does Swagger work?** → See SWAGGER_VISUAL_GUIDE.md

---

**Your backend is ready!** 🚀

Open http://localhost:5203/swagger right now and start exploring! 🎉
