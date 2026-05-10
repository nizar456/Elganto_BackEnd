# 📊 Portfolio API Endpoints Documentation

## Overview

Complete REST API for portfolio management with Blazor frontend integration.

---

## 🎯 API Endpoints Summary

### Authentication Endpoints
- `POST /api/auth/signup` - User registration
- `POST /api/auth/verify-email` - Email verification
- `GET /api/auth/verify-email` - Email verification (from email link)
- `POST /api/auth/login` - User login

### Portfolio Management
- `POST /api/portfolios` - Create portfolio
- `GET /api/portfolios/{id}` - Get portfolio by ID
- `GET /api/portfolios/user/{userId}` - Get user's portfolio
- `PUT /api/portfolios/{id}/publish` - Update publish status
- `DELETE /api/portfolios/{id}` - Delete portfolio

### Profile Management
- `GET /api/portfolios/{portfolioId}/profile` - Get profile
- `PUT /api/portfolios/{portfolioId}/profile` - Create/Update profile

### Theme Customization
- `GET /api/portfolios/{portfolioId}/theme` - Get theme
- `PUT /api/portfolios/{portfolioId}/theme` - Update theme

### Sections Management
- `GET /api/portfolios/{portfolioId}/sections` - Get all sections
- `GET /api/portfolios/{portfolioId}/sections/{sectionId}` - Get single section
- `POST /api/portfolios/{portfolioId}/sections` - Create section
- `PUT /api/portfolios/{portfolioId}/sections/{sectionId}` - Update section
- `DELETE /api/portfolios/{portfolioId}/sections/{sectionId}` - Delete section

### Section Items Management
- `GET /api/portfolios/{portfolioId}/sections/{sectionId}/items` - Get all items
- `GET /api/portfolios/{portfolioId}/sections/{sectionId}/items/{itemId}` - Get single item
- `POST /api/portfolios/{portfolioId}/sections/{sectionId}/items` - Create item
- `PUT /api/portfolios/{portfolioId}/sections/{sectionId}/items/{itemId}` - Update item
- `DELETE /api/portfolios/{portfolioId}/sections/{sectionId}/items/{itemId}` - Delete item

### Media Management
- `GET /api/portfolios/{portfolioId}/media` - Get all media files
- `GET /api/portfolios/{portfolioId}/media/{mediaId}` - Get single media file
- `POST /api/portfolios/{portfolioId}/media` - Upload/Add media
- `DELETE /api/portfolios/{portfolioId}/media/{mediaId}` - Delete media

---

## 📝 Detailed Endpoint Documentation

### Portfolio Endpoints

#### Create Portfolio
```http
POST /api/portfolios
Content-Type: application/json

{
  "userId": "550e8400-e29b-41d4-a716-446655440000"
}
```

**Response (201 Created):**
```json
{
  "id": 1,
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "isPublished": false,
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z"
}
```

#### Get User's Portfolio
```http
GET /api/portfolios/user/{userId}
```

#### Update Portfolio Publish Status
```http
PUT /api/portfolios/{id}/publish
Content-Type: application/json

{
  "isPublished": true
}
```

#### Delete Portfolio
```http
DELETE /api/portfolios/{id}
```

---

### Profile Endpoints

#### Get Profile
```http
GET /api/portfolios/{portfolioId}/profile
```

**Response (200 OK):**
```json
{
  "id": 1,
  "portfolioId": 1,
  "fullName": "John Doe",
  "title": "Software Developer",
  "bio": "Passionate about creating amazing web applications",
  "profileImageUrl": "https://example.com/image.jpg",
  "location": "New York, USA",
  "email": "john@example.com",
  "phone": "+1234567890"
}
```

#### Create/Update Profile
```http
PUT /api/portfolios/{portfolioId}/profile
Content-Type: application/json

{
  "fullName": "John Doe",
  "title": "Senior Developer",
  "bio": "10+ years of experience in web development",
  "profileImageUrl": "https://example.com/profile.jpg",
  "location": "San Francisco, USA",
  "email": "john@example.com",
  "phone": "+1234567890"
}
```

---

### Theme Endpoints

#### Get Theme
```http
GET /api/portfolios/{portfolioId}/theme
```

**Response (200 OK):**
```json
{
  "id": 1,
  "portfolioId": 1,
  "primaryColor": "#007BFF",
  "backgroundColor": "#FFFFFF",
  "textColor": "#333333",
  "fontFamily": "Arial",
  "layout": "minimal",
  "backgroundType": "solid",
  "backgroundValue": "#FFFFFF"
}
```

#### Update Theme
```http
PUT /api/portfolios/{portfolioId}/theme
Content-Type: application/json

{
  "primaryColor": "#FF5733",
  "backgroundColor": "#F5F5F5",
  "textColor": "#222222",
  "fontFamily": "Open Sans",
  "layout": "grid",
  "backgroundType": "gradient",
  "backgroundValue": "#FF5733-#007BFF"
}
```

---

### Section Endpoints

#### Get All Sections
```http
GET /api/portfolios/{portfolioId}/sections
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "portfolioId": 1,
    "type": "about",
    "title": "About Me",
    "position": 1,
    "isVisible": true,
    "items": []
  },
  {
    "id": 2,
    "portfolioId": 1,
    "type": "projects",
    "title": "My Projects",
    "position": 2,
    "isVisible": true,
    "items": []
  }
]
```

#### Create Section
```http
POST /api/portfolios/{portfolioId}/sections
Content-Type: application/json

{
  "type": "projects",
  "title": "My Projects",
  "position": 1,
  "isVisible": true
}
```

#### Update Section
```http
PUT /api/portfolios/{portfolioId}/sections/{sectionId}
Content-Type: application/json

{
  "title": "Featured Projects",
  "position": 2,
  "isVisible": true
}
```

#### Delete Section
```http
DELETE /api/portfolios/{portfolioId}/sections/{sectionId}
```

---

### Section Items Endpoints

#### Get All Items in Section
```http
GET /api/portfolios/{portfolioId}/sections/{sectionId}/items
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "sectionId": 2,
    "contentJson": "{\"title\": \"Project 1\", \"description\": \"Amazing project\", \"link\": \"https://example.com\"}",
    "position": 1
  }
]
```

#### Create Section Item
```http
POST /api/portfolios/{portfolioId}/sections/{sectionId}/items
Content-Type: application/json

{
  "contentJson": "{\"title\": \"My Project\", \"description\": \"A great project\", \"technologies\": [\"React\", \"Node.js\"], \"link\": \"https://project.com\"}",
  "position": 1
}
```

#### Update Section Item
```http
PUT /api/portfolios/{portfolioId}/sections/{sectionId}/items/{itemId}
Content-Type: application/json

{
  "contentJson": "{\"title\": \"Updated Project\", \"description\": \"Updated description\"}",
  "position": 1
}
```

---

### Media Endpoints

#### Get All Media Files
```http
GET /api/portfolios/{portfolioId}/media
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "portfolioId": 1,
    "url": "https://cdn.example.com/image1.jpg",
    "type": "image/jpeg",
    "fileName": "project-screenshot.jpg",
    "createdAt": "2024-01-15T10:30:00Z"
  }
]
```

#### Upload/Add Media
```http
POST /api/portfolios/{portfolioId}/media
Content-Type: application/json

{
  "url": "https://cdn.example.com/image.jpg",
  "type": "image/jpeg",
  "fileName": "portfolio-image.jpg"
}
```

#### Delete Media
```http
DELETE /api/portfolios/{portfolioId}/media/{mediaId}
```

---

## 🔄 Common Response Formats

### Success Response (200 OK)
```json
{
  "data": { /* entity data */ },
  "message": "Operation successful"
}
```

### Error Response (400/404/500)
```json
{
  "message": "Error description",
  "errors": ["Error 1", "Error 2"]
}
```

### Created Response (201)
Location header contains the URL of the newly created resource.

---

## 🗂️ Data Models

### Portfolio
```
{
  id: int,
  userId: Guid,
  isPublished: bool,
  createdAt: datetime,
  updatedAt: datetime
}
```

### Profile
```
{
  id: int,
  portfolioId: int,
  fullName: string,
  title: string,
  bio: string,
  profileImageUrl: string,
  location: string,
  email: string,
  phone: string
}
```

### Theme
```
{
  id: int,
  portfolioId: int,
  primaryColor: string (hex),
  backgroundColor: string (hex),
  textColor: string (hex),
  fontFamily: string,
  layout: string,
  backgroundType: string,
  backgroundValue: string
}
```

### Section
```
{
  id: int,
  portfolioId: int,
  type: string,
  title: string,
  position: int,
  isVisible: bool,
  items: SectionItem[]
}
```

### SectionItem
```
{
  id: int,
  sectionId: int,
  contentJson: string (JSON),
  position: int
}
```

### Media
```
{
  id: int,
  portfolioId: int,
  url: string,
  type: string,
  fileName: string,
  createdAt: datetime
}
```

---

## 🔐 Authentication

Currently, endpoints are not protected. Add JWT bearer token authentication when needed:

```http
GET /api/portfolios/{id}
Authorization: Bearer {jwt_token}
```

---

## 🚀 Integration with Blazor

### Example: Create Portfolio from Blazor
```csharp
var response = await Http.PostAsJsonAsync("api/portfolios", new { userId = currentUserId });
var portfolio = await response.Content.ReadAsAsync<PortfolioDto>();
```

### Example: Update Profile from Blazor
```csharp
var profileData = new { fullName = "John", title = "Developer", ... };
var response = await Http.PutAsJsonAsync($"api/portfolios/{portfolioId}/profile", profileData);
```

---

## ✅ Testing

Access Swagger UI at: **http://localhost:5203/swagger** or **https://localhost:7240/swagger**

All endpoints are documented and testable directly from Swagger UI.

---

## 📌 Important Notes

1. **Portfolio Creation**: User can only have ONE portfolio. Second creation will return error.
2. **Profile & Theme**: Created automatically when portfolio is created with default values.
3. **Sections & Items**: Use Position field to order items (lower numbers appear first).
4. **Section Items**: ContentJson is flexible - structure depends on section type.
5. **Media**: URL should be a valid HTTP/HTTPS URL or relative path.
6. **CORS**: Currently allows Blazor localhost origins.

---

## 🔄 Typical Workflow for Blazor

1. **User Registration** → `POST /api/auth/signup`
2. **Verify Email** → `GET /api/auth/verify-email?email=...&token=...`
3. **User Login** → `POST /api/auth/login`
4. **Create Portfolio** → `POST /api/portfolios`
5. **Update Profile** → `PUT /api/portfolios/{portfolioId}/profile`
6. **Customize Theme** → `PUT /api/portfolios/{portfolioId}/theme`
7. **Create Sections** → `POST /api/portfolios/{portfolioId}/sections`
8. **Add Section Items** → `POST /api/portfolios/{portfolioId}/sections/{sectionId}/items`
9. **Upload Media** → `POST /api/portfolios/{portfolioId}/media`
10. **Publish Portfolio** → `PUT /api/portfolios/{portfolioId}/publish`

---

**Ready to build your Blazor frontend! 🎉**
