# 🎨 SWAGGER UI - Visual Guide

## What You'll See When You Open Swagger

### 1. **Top Header**
```
┌─────────────────────────────────────────────────────────────────────┐
│ Eleganto API (v1.0)                                    🟢 Authorize  │
│ Portfolio Management System API                                      │
│ Contact: Eleganto Team (support@eleganto.com)                        │
└─────────────────────────────────────────────────────────────────────┘
```

### 2. **Authorization Button** (Green)
```
When you click the Authorize button:
┌──────────────────────────────────────────┐
│ Authorize                                │
├──────────────────────────────────────────┤
│ Authorization (http)                     │
│ ┌────────────────────────────────────┐  │
│ │ Bearer {paste token here}          │  │
│ └────────────────────────────────────┘  │
│                                         │
│ ┌─────────────────────────────────────┐ │
│ │  Authorize  │  Close                 │ │
│ └─────────────────────────────────────┘ │
└──────────────────────────────────────────┘
```

### 3. **Endpoint Groups**

```
▼ auth-controller (Public - No JWT)
  ├─ POST /api/auth/signup
  ├─ POST /api/auth/login  
  ├─ GET  /api/auth/verify-email
  └─ POST /api/auth/verify-email

▼ portfolios-controller (Protected - JWT Required 🔒)
  ├─ POST   /api/portfolios
  ├─ GET    /api/portfolios/{id}
  ├─ GET    /api/portfolios/user/{userId}
  ├─ PUT    /api/portfolios/{id}/publish
  └─ DELETE /api/portfolios/{id}

▼ profiles-controller (Protected - JWT Required 🔒)
  ├─ GET /api/portfolios/{portfolioId}/profile
  └─ PUT /api/portfolios/{portfolioId}/profile

▼ themes-controller (Protected - JWT Required 🔒)
  ├─ GET /api/portfolios/{portfolioId}/theme
  └─ PUT /api/portfolios/{portfolioId}/theme

▼ sections-controller (Protected - JWT Required 🔒)
  ├─ GET    /api/portfolios/{portfolioId}/sections
  ├─ GET    /api/portfolios/{portfolioId}/sections/{sectionId}
  ├─ POST   /api/portfolios/{portfolioId}/sections
  ├─ PUT    /api/portfolios/{portfolioId}/sections/{sectionId}
  └─ DELETE /api/portfolios/{portfolioId}/sections/{sectionId}

...and more
```

---

## What You'll See When You Click an Endpoint

### Example: POST /api/auth/login

```
┌──────────────────────────────────────────────────────────────────┐
│ POST /api/auth/login                                 Try it out   │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Authenticate user and return JWT token.                          │
│ Email must be verified before login is allowed.                  │
│                                                                  │
│ Request body ★ required                                          │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ {                                                          │  │
│ │   "email": "john@example.com",                             │  │
│ │   "password": "SecurePass123!"                             │  │
│ │ }                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ Responses:                                                       │
│                                                                  │
│ ▼ 200 Success                                                    │
│   ┌────────────────────────────────────────────────────────────┐ │
│   │ {                                                          │ │
│   │   "success": true,                                         │ │
│   │   "message": "Login successful.",                          │ │
│   │   "userId": "550e8400-e29b-41d4-a716-446655440000",       │ │
│   │   "email": "john@example.com",                             │ │
│   │   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI...",              │ │
│   │   "errors": []                                             │ │
│   │ }                                                          │ │
│   └────────────────────────────────────────────────────────────┘ │
│                                                                  │
│ ▼ 401 Unauthorized                                               │
│   Invalid credentials or email not verified                      │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## Click "Try it out"

### What You'll See:

```
┌──────────────────────────────────────────────────────────────────┐
│ POST /api/auth/login                              Cancel │ Clear  │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Request body                                                     │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ {                                                          │  │
│ │   "email": "string",                                       │  │
│ │   "password": "string"                                     │  │
│ │ }                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │                        Execute                            │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ Curl                                                             │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ curl -X POST "https://localhost:7240/api/auth/login"      │  │
│ │   -H "accept: text/plain"                                 │  │
│ │   -H "Content-Type: application/json"                     │  │
│ │   -d "{\"email\":\"string\",\"password\":\"string\"}"     │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## After You Click Execute

### Response Section:

```
┌──────────────────────────────────────────────────────────────────┐
│ Responses                                                        │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Code          Description                                        │
│ 200           Success (Response body shown below)                │
│                                                                  │
│ Response headers                                                 │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ Content-Type: application/json; charset=utf-8             │  │
│ │ Date: Mon, 15 Jan 2024 10:30:00 GMT                        │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ Response body                                                    │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ {                                                          │  │
│ │   "success": true,                                         │  │
│ │   "message": "Login successful.",                          │  │
│ │   "userId": "550e8400-e29b-41d4-a716-446655440000",       │  │
│ │   "email": "john@example.com",                             │  │
│ │   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eye...", │  │
│ │   "errors": []                                             │  │
│ │ }                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ ⬜ Copy value                                                    │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## Protected Endpoint Example

### GET /api/portfolios/{id}

```
┌──────────────────────────────────────────────────────────────────┐
│ GET /api/portfolios/{id}                           🔒 Try it out │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Get portfolio by ID.                                             │
│                                                                  │
│ Parameters                                                       │
│                                                                  │
│ ★ id (path)                                                      │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ 1                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│ The portfolio's unique identifier                                │
│                                                                  │
│ Responses                                                        │
│                                                                  │
│ ▼ 200 Portfolio found                                            │
│   Example Value:                                                 │
│   {                                                              │
│     "id": 0,                                                     │
│     "userId": "string (uuid)",                                   │
│     "isPublished": true,                                         │
│     "createdAt": "2024-01-15T10:30:00Z",                         │
│     "updatedAt": "2024-01-15T10:30:00Z"                          │
│   }                                                              │
│                                                                  │
│ ▼ 404 Not Found                                                  │
│   Portfolio not found.                                           │
│                                                                  │
│ ▼ 401 Unauthorized 🔒                                            │
│   JWT token required                                             │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘

NOTE: 🔒 Lock icon means JWT token is required!
```

---

## Authorization Header in Protected Endpoints

When you authorize with a token, here's what Swagger does:

```
BEFORE Authorization:
┌────────────────────────────────────────┐
│ GET /api/portfolios/1                  │
│ Headers:                               │
│ - No Authorization header              │
│ Result: 401 Unauthorized               │
└────────────────────────────────────────┘

AFTER Authorization (click Authorize button & paste token):
┌────────────────────────────────────────┐
│ GET /api/portfolios/1                  │
│ Headers:                               │
│ - Authorization: Bearer {your_token}   │
│ Result: 200 OK with portfolio data     │
└────────────────────────────────────────┘
```

---

## PUT Request Example

### PUT /api/portfolios/{portfolioId}/profile

```
┌──────────────────────────────────────────────────────────────────┐
│ PUT /api/portfolios/{portfolioId}/profile   🔒  Try it out       │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│ Create or update profile.                                        │
│                                                                  │
│ Parameters                                                       │
│                                                                  │
│ ★ portfolioId (path)                                             │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ 1                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ Request body ★ required                                          │
│ ┌────────────────────────────────────────────────────────────┐  │
│ │ {                                                          │  │
│ │   "fullName": "John Doe",                                  │  │
│ │   "title": "Software Developer",                           │  │
│ │   "bio": "Passionate about creating...",                   │  │
│ │   "profileImageUrl": "https://example.com/john.jpg",       │  │
│ │   "location": "New York, USA",                             │  │
│ │   "email": "john@example.com",                             │  │
│ │   "phone": "+1234567890"                                   │  │
│ │ }                                                          │  │
│ └────────────────────────────────────────────────────────────┘  │
│                                                                  │
│ ▼ 200 Success                                                    │
│   Returns updated profile object                                 │
│                                                                  │
│ ▼ 404 Not Found                                                  │
│   Portfolio not found.                                           │
│                                                                  │
│ ▼ 401 Unauthorized 🔒                                            │
│   JWT token required                                             │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## All Visible Information

### For Each Endpoint You'll See:

✅ **Endpoint Path**
- Method (GET, POST, PUT, DELETE)
- URL path
- Path parameters

✅ **Description**
- Summary
- Detailed explanation
- Usage notes

✅ **Authentication**
- 🔒 Lock icon if JWT required
- Note about authorization

✅ **Parameters**
- Name and type
- Required (*)
- Description
- Examples

✅ **Request Body**
- JSON schema
- Field types
- Required fields
- Example values

✅ **Responses**
- Status code
- Description
- Example response body
- Response headers

✅ **Headers**
- Authorization header shown
- Content-Type shown
- Custom headers documented

✅ **Try It Out**
- Interactive form to test
- Parameter input fields
- Body editor
- Execute button

✅ **Copy Curl**
- Full curl command
- All headers included
- Can paste in terminal

---

## The Complete Workflow

```
1. Open Swagger UI
   ↓
2. See all endpoints listed
   ↓
3. Find endpoint you want to test
   ↓
4. Read description and examples
   ↓
5. For protected endpoints (🔒):
   - Click Authorize button
   - Login to get JWT token
   - Paste token with "Bearer " prefix
   ↓
6. Click "Try it out" on endpoint
   ↓
7. Fill in parameters and request body
   ↓
8. Click "Execute"
   ↓
9. See actual response from server
   ↓
10. Review status code and response body
    ↓
11. Copy curl command if needed
    ↓
12. Use example for frontend development
```

---

## Color Coding

```
🟢 Green - Success (200, 201)
🟡 Yellow - Client Error (400, 401, 404)
🔴 Red - Server Error (500)
🔒 Red Lock - Authentication Required
```

---

## Key Takeaway

**Swagger UI shows you EVERYTHING:**
- ✅ What the endpoint does
- ✅ What parameters it needs
- ✅ What the request should look like
- ✅ What the response will be
- ✅ What can go wrong
- ✅ How to authorize with JWT
- ✅ How to test it
- ✅ How to copy the request as curl

**No guessing needed!** 🎉
