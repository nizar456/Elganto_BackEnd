# 📖 Swagger UI - Complete Documentation Guide

## Overview

Your API now has full Swagger documentation with:
- ✅ XML comments from all controllers and endpoints
- ✅ Request/Response examples
- ✅ Header documentation
- ✅ JWT Authentication (Authorization header)
- ✅ Status codes and error descriptions
- ✅ Detailed parameter documentation

---

## 🚀 Accessing Swagger UI

Open your browser and navigate to:

### Development URLs
- **Swagger UI**: `http://localhost:5203/swagger` or `https://localhost:7240/swagger`
- **Scalar UI**: `http://localhost:5203/scalar/v1` or `https://localhost:7240/scalar/v1`

---

## 🔐 Using JWT Authentication in Swagger

### Step 1: Login to Get JWT Token

1. Find the `POST /api/auth/login` endpoint
2. Click on it to expand
3. Enter your email and password in the request body:
   ```json
   {
     "email": "john@example.com",
     "password": "SecurePass123!"
   }
   ```
4. Click **Execute**
5. Copy the `token` value from the response

### Step 2: Add JWT Token to Authorization Header

**Method 1: Using Swagger UI's Authorize Button**
1. Click the green **Authorize** button at the top-right of Swagger UI
2. In the **Value** field, paste: `Bearer {your_token_here}`
   - Example: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
3. Click **Authorize**
4. Click **Close**
5. Now all protected endpoints will include your JWT token

**Method 2: Manual Header Entry**
1. For each request, scroll down to the **Curl** section
2. Add the header manually: `-H "Authorization: Bearer {token}"`

### Step 3: Call Protected Endpoints

Once authorized:
1. Expand any endpoint that requires authentication (marked with 🔒)
2. Click **Try it out**
3. Fill in required parameters
4. Click **Execute**
5. See the full request and response

---

## 📝 What You'll See in Swagger

### Endpoint Information

For each endpoint, you'll see:

```
POST /api/portfolios
│
├─ Summary: Create a new portfolio for user.
│  A user can only have one portfolio.
│
├─ Parameters:
│  └─ request (body, required)
│     - userId: string (Guid format)
│
├─ Responses:
│  ├─ 201 Created
│  │  ├─ Content-Type: application/json
│  │  └─ Example:
│  │     {
│  │       "id": 1,
│  │       "userId": "550e8400-e29b-41d4-a716-446655440000",
│  │       "isPublished": false,
│  │       "createdAt": "2024-01-15T10:30:00Z",
│  │       "updatedAt": "2024-01-15T10:30:00Z"
│  │     }
│  ├─ 400 Bad Request
│  │  └─ User already has a portfolio.
│  └─ 401 Unauthorized
│     └─ JWT token required
│
└─ Authentication: Bearer {JWT_TOKEN}
```

### Request Examples

Click "Try it out" to see:
- Parameter input fields
- Request body editor
- Header display
- Full curl command

### Response Display

After executing, you'll see:
- **Status Code** (200, 201, 400, 404, 500, etc.)
- **Response Body** (formatted JSON)
- **Response Headers**
- **Response Time**
- **Response Size**

---

## 🔍 Key Endpoints Documentation

### Authentication (No JWT Required)

#### `POST /api/auth/signup`
**Description**: Register a new user account
**Request**:
```json
{
  "email": "john@example.com",
  "password": "SecurePass123!",
  "confirmPassword": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```
**Response** (200):
```json
{
  "success": true,
  "message": "Registration successful. Please check your email to verify your account.",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "email": "john@example.com",
  "token": null,
  "errors": []
}
```

---

#### `POST /api/auth/login`
**Description**: Authenticate user and get JWT token
**Request**:
```json
{
  "email": "john@example.com",
  "password": "SecurePass123!"
}
```
**Response** (200):
```json
{
  "success": true,
  "message": "Login successful.",
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI1NTBlODQwMC1lMjliLTQxZDQtYTcxNi00NDY2NTU0NDAwMDAiLCJlbWFpbCI6ImpvaG5AZXhhbXBsZS5jb20iLCJpYXQiOjE3MDUzMjEwMDB9.xyz...",
  "errors": []
}
```

**Copy this token for authorization!**

---

### Portfolio Endpoints (JWT Required 🔒)

#### `POST /api/portfolios`
**Description**: Create new portfolio (requires JWT)
**Request Headers**:
```
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json
```
**Request Body**:
```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000"
}
```
**Response** (201):
```json
{
  "id": 1,
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "isPublished": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

---

#### `GET /api/portfolios/{id}`
**Description**: Get portfolio by ID (requires JWT)
**Request Headers**:
```
Authorization: Bearer {JWT_TOKEN}
```
**Path Parameters**:
- `id` (integer) - Portfolio ID

**Response** (200):
```json
{
  "id": 1,
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "isPublished": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

---

#### `PUT /api/portfolios/{id}/profile`
**Description**: Update user profile (requires JWT)
**Request Headers**:
```
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json
```
**Path Parameters**:
- `id` (integer) - Portfolio ID

**Request Body**:
```json
{
  "fullName": "John Doe",
  "title": "Senior Developer",
  "bio": "Passionate about coding",
  "profileImageUrl": "https://example.com/john.jpg",
  "location": "New York, USA",
  "email": "john@example.com",
  "phone": "+1234567890"
}
```

**Response** (200):
```json
{
  "id": 1,
  "portfolioId": 1,
  "fullName": "John Doe",
  "title": "Senior Developer",
  "bio": "Passionate about coding",
  "profileImageUrl": "https://example.com/john.jpg",
  "location": "New York, USA",
  "email": "john@example.com",
  "phone": "+1234567890"
}
```

---

## 🔑 HTTP Headers Displayed

For each endpoint, Swagger will show:

### Request Headers
```
Authorization: Bearer {JWT_TOKEN}
Content-Type: application/json
Accept: application/json
User-Agent: Swagger UI
```

### Response Headers
```
Content-Type: application/json; charset=utf-8
Content-Length: 245
Server: Microsoft-IIS/10.0
Cache-Control: no-cache, no-store, must-revalidate
Date: Mon, 15 Jan 2024 10:30:00 GMT
```

---

## 📊 Response Status Codes

All endpoints document their possible responses:

| Status | Meaning |
|--------|---------|
| **200 OK** | Successful request |
| **201 Created** | Resource created successfully |
| **400 Bad Request** | Invalid input data |
| **401 Unauthorized** | JWT token missing or invalid |
| **404 Not Found** | Resource not found |
| **500 Internal Server Error** | Server error |

---

## 🧪 Testing Workflow in Swagger

### 1. **Register New User**
```
POST /api/auth/signup
→ Get userId
→ Check email for verification link
```

### 2. **Verify Email**
```
GET /api/auth/verify-email?email=...&token=...
→ Email verified
```

### 3. **Login**
```
POST /api/auth/login
→ Copy JWT token
→ Click Authorize button
→ Paste token
```

### 4. **Create Portfolio**
```
POST /api/portfolios
→ Supply userId
→ Get portfolioId
```

### 5. **Update Profile**
```
PUT /api/portfolios/{portfolioId}/profile
→ Fill in profile details
→ Verify changes
```

### 6. **View All Endpoints**
```
GET /api/portfolios/user/{userId}
GET /api/portfolios/{id}
PUT /api/portfolios/{id}/publish
DELETE /api/portfolios/{id}
...and many more
```

---

## 💡 Pro Tips

### Tip 1: Copy Curl Command
1. Execute a request in Swagger
2. Scroll down to see the **Curl** command
3. Copy it to use in Postman or terminal
4. Great for debugging!

### Tip 2: View Response Headers
1. After executing a request
2. Click on the **Response headers** section
3. See all HTTP headers returned by the server

### Tip 3: Test Error Cases
1. Send invalid data (e.g., wrong password)
2. See 401 Unauthorized response
3. See error message explaining the issue

### Tip 4: Download as OpenAPI JSON
1. Scroll to the bottom of Swagger
2. Find the **"https://localhost:7240/swagger/v1/swagger.json"** link
3. Save the JSON file
4. Use it in other tools (Postman, Client generators, etc.)

---

## 🛠️ Using Response Examples

Swagger shows you example payloads:

```json
Request Example:
{
  "fullName": "John Doe",
  "title": "Developer",
  "bio": "Bio text",
  "profileImageUrl": "url",
  "location": "City",
  "email": "email@example.com",
  "phone": "+1234567890"
}

Response Example (200):
{
  "id": 1,
  "portfolioId": 1,
  "fullName": "John Doe",
  "title": "Developer",
  "bio": "Bio text",
  "profileImageUrl": "url",
  "location": "City",
  "email": "email@example.com",
  "phone": "+1234567890"
}
```

---

## 📚 All Available Sections in Swagger

### At the Top
- **Swagger UI Title**: "Eleganto API"
- **Version**: v1.0
- **Description**: Portfolio Management System API

### Authorize Button
- Click to add JWT token globally
- Appears as green button in top-right

### Endpoints Grouped By Controller
- **auth-controller** - Authentication
- **portfolios-controller** - Portfolio CRUD
- **profiles-controller** - Profile management
- **themes-controller** - Theme customization
- **sections-controller** - Sections management
- **section-items-controller** - Section items
- **media-controller** - Media management

### For Each Endpoint
- HTTP Method (GET, POST, PUT, DELETE)
- Endpoint path
- Summary and description
- Parameters (path, query, body)
- Request body schema
- Response schemas (200, 400, 401, 404, 500)
- Example requests and responses
- Required authentication

---

## 🚨 Common Issues & Solutions

### "Unauthorized 401"
**Problem**: JWT token is missing or expired
**Solution**:
1. Login again with `POST /api/auth/login`
2. Copy the new token
3. Click Authorize button
4. Paste the new token

### "Invalid token"
**Problem**: Token format is wrong
**Solution**: Make sure token includes "Bearer " prefix
- Wrong: `eyJhbGc...`
- Correct: `Bearer eyJhbGc...`

### "No responses from server"
**Problem**: Server might be down
**Solution**:
1. Check if application is running
2. Verify correct URL (localhost:5203 or 7240)
3. Check firewall settings

### "CORS Error"
**Problem**: Frontend calling API from different origin
**Solution**: CORS is configured for Blazor origins, ensure frontend is on allowed origin

---

## 📞 Need Help?

1. **Check endpoint documentation** - Each endpoint has detailed comments
2. **Review examples** - See request/response examples in Swagger
3. **Test in Swagger** - Try "Try it out" button
4. **Check error messages** - Response includes helpful error descriptions

---

**Your API is fully documented and ready to use! 🎉**

Navigate to **http://localhost:5203/swagger** to get started!
