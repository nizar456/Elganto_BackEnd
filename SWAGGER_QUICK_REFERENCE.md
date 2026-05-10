# 🎯 JWT & Swagger Quick Reference

## 5-Minute Setup

### 1. Start the App
```bash
dotnet run
```

### 2. Open Swagger
```
http://localhost:5203/swagger
```

### 3. Register User
```
POST /api/auth/signup
{
  "email": "test@example.com",
  "password": "Password123!",
  "confirmPassword": "Password123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

### 4. Verify Email
Check your email inbox for verification link and click it.

### 5. Login
```
POST /api/auth/login
{
  "email": "test@example.com",
  "password": "Password123!"
}
```

**Copy the token from response!**

### 6. Add Token to Swagger
1. Click green **Authorize** button (top-right)
2. In **Value** field, paste: `Bearer {YOUR_TOKEN}`
3. Click **Authorize**
4. Click **Close**

### 7. Use Protected Endpoints
Now you can test all endpoints that require authentication! 🔓

---

## What Swagger Shows You

### ✅ Authentication Headers
```
Authorization: Bearer {token}
Content-Type: application/json
```

### ✅ Request Bodies with Examples
```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000"
}
```

### ✅ Response Examples
```json
{
  "id": 1,
  "userId": "550e8400...",
  "isPublished": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

### ✅ Status Codes
- 200 OK
- 201 Created
- 400 Bad Request
- 401 Unauthorized
- 404 Not Found
- 500 Server Error

### ✅ Parameter Documentation
- Path parameters (in URL)
- Query parameters (in URL)
- Body parameters (in request body)
- Header requirements

---

## Token Format

### Valid Token Header
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI1NTBlODQwMC1lMjliLTQxZDQtYTcxNi00NDY2NTU0NDAwMDAiLCJlbWFpbCI6ImpvaG5AZXhhbXBsZS5jb20iLCJpYXQiOjE3MDUzMjEwMDB9.xyz
```

### Invalid Formats
❌ `eyJhbGciO...` (missing "Bearer ")
❌ `bearer eyJhbGc...` (lowercase "bearer")
❌ `Bearer` (token missing)

---

## Swagger UI Buttons

| Button | Function |
|--------|----------|
| 🟢 **Authorize** | Add JWT token for all requests |
| 📝 **Try it out** | Test endpoint directly |
| ▶️ **Execute** | Send the request |
| 📋 **Copy** | Copy curl command |
| 💾 **Download** | Download response |

---

## Common Endpoints

```
# No JWT required
POST   /api/auth/signup          # Register
GET    /api/auth/verify-email    # Verify email
POST   /api/auth/login           # Login & get token

# JWT required
POST   /api/portfolios           # Create portfolio
GET    /api/portfolios/{id}      # Get portfolio
GET    /api/portfolios/user/{userId}  # Get user's portfolio
PUT    /api/portfolios/{id}/profile   # Update profile
PUT    /api/portfolios/{id}/theme     # Update theme
POST   /api/portfolios/{id}/sections  # Create section
...and many more
```

---

## Response Format

### Success (200, 201)
```json
{
  "id": 1,
  "userId": "...",
  "isPublished": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

### Error (400, 404, 500)
```json
{
  "message": "Error description",
  "errors": ["Error detail 1", "Error detail 2"]
}
```

---

## Testing Checklist

- [ ] Start application
- [ ] Open http://localhost:5203/swagger
- [ ] Register new user (POST /auth/signup)
- [ ] Verify email (check inbox)
- [ ] Login (POST /auth/login)
- [ ] Copy JWT token
- [ ] Click Authorize button
- [ ] Paste token with "Bearer " prefix
- [ ] Create portfolio (POST /portfolios)
- [ ] View portfolio (GET /portfolios/{id})
- [ ] Test other endpoints

---

## Headers Table

| Header | Value | Required |
|--------|-------|----------|
| **Authorization** | Bearer {token} | ✅ Yes (for protected endpoints) |
| **Content-Type** | application/json | ✅ Yes (for POST/PUT) |
| **Accept** | application/json | ❌ No |

---

## Why Swagger is Awesome

1. **Interactive Testing** - Test API directly from browser
2. **Documentation** - See all endpoints, parameters, responses
3. **Authorization** - Built-in JWT token management
4. **Examples** - Request/response examples included
5. **Curl Export** - Copy curl commands for terminal
6. **Schema Validation** - See request/response structure
7. **Status Codes** - Understand all possible responses
8. **Error Messages** - See what can go wrong

---

## Swagger Files Generated

✅ **XML Documentation**
- `bin/Debug/net10.0/Elganto_BackEnd.xml`
- Contains all XML comments from code
- Automatically loaded into Swagger

✅ **OpenAPI Schema**
- Available at `/swagger/v1/swagger.json`
- Use in Postman, client generators, etc.

✅ **Swagger UI**
- Available at `/swagger`
- Beautiful interactive documentation

✅ **Scalar UI** (Alternative)
- Available at `/scalar/v1`
- Modern alternative to Swagger UI

---

## Best Practices

✅ **Always include Authorization header** for protected endpoints
✅ **Copy full token** including the long string
✅ **Use Authorize button** instead of manual header input
✅ **Check response status code** (200 = success, 400+ = error)
✅ **Read error messages** for debugging
✅ **Test in Swagger first** before coding frontend
✅ **Try different parameter values** to understand API
✅ **Save working requests** for reference

---

🎉 **Your API is fully documented and tested!**

**Next: Build your Blazor frontend to consume these APIs!**
