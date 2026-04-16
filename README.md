# Eleganto — Backend

## Overview

**Eleganto** is a SaaS platform that allows users to create and publish a fully customizable personal portfolio page without writing any code.

The backend is built using **ASP.NET Core** and provides the core services for:

* User authentication
* Portfolio creation
* Section management
* Theme customization
* Image handling
* Publishing portfolios
* Delivering portfolio data to the frontend

The backend exposes a REST API used by the frontend to manage user data and portfolios.

---

# Architecture

The backend follows a **Clean Architecture** approach to ensure maintainability, scalability, and separation of concerns.

Project layers:

```
Eleganto.Backend
│
├── Domain
│   ├── Entities
│   ├── Enums
│   └── Interfaces
│
├── Application
│   ├── DTOs
│   ├── Services
│   └── UseCases
│
├── Infrastructure
│   ├── Data
│   ├── Repositories
│   └── ExternalServices
│
└── WebAPI
    ├── Controllers
    ├── Middleware
    └── Configuration
```

---

# Core Features

## Authentication

Eleganto uses **ASP.NET Core Identity** for authentication and user management.

Features include:

* User registration
* Login / Logout
* Password hashing
* Email confirmation (optional)
* Password reset
* Secure authentication tokens

---

## Portfolio Management

Users can create and manage their personal portfolios.

Each portfolio contains:

* Profile information
* Design configuration
* Dynamic sections
* Images and links
* Publication settings

Portfolios can be published to a public URL such as:

```
portfolioapp.com/username
```

---

## Portfolio Customization

Users can customize their page through various design options:

* Primary color
* Background color
* Typography
* Layout style
* Background image
* Section ordering

All customization settings are stored in the database and returned through the API.

---

## Section System

Eleganto uses a **dynamic section system** that allows users to add multiple types of sections.

Examples:

* About
* Projects
* Skills
* Links
* Gallery
* Contact

Each section can contain multiple items and can be reordered.

---

# Database

The backend uses **SQL Server** with **Entity Framework Core** as the ORM.

Main tables include:

Users
Portfolios
Themes
Sections
SectionItems

Example structure:

Users

```
Id
Email
Username
PasswordHash
CreatedAt
```

Portfolios

```
Id
UserId
Title
Bio
ProfileImage
ThemeId
IsPublished
Subdomain
```

Sections

```
Id
PortfolioId
Type
Title
Position
```

SectionItems

```
Id
SectionId
Title
Description
Image
Link
```

---

# API Endpoints

Authentication

```
POST /api/auth/register
POST /api/auth/login
POST /api/auth/logout
```

Portfolio

```
GET /api/portfolio/{username}
POST /api/portfolio
PUT /api/portfolio
DELETE /api/portfolio
```

Sections

```
POST /api/sections
PUT /api/sections/{id}
DELETE /api/sections/{id}
```

Publishing

```
POST /api/portfolio/publish
POST /api/portfolio/unpublish
```

---

# File Storage

Images uploaded by users may be stored in:

* Local storage (`wwwroot/uploads`)
* Cloud storage (recommended for production)

Possible providers:

* Azure Blob Storage
* AWS S3
* Cloudinary

---

# Security

Security features implemented in the backend:

* HTTPS enforcement
* Input validation
* Secure password hashing
* Authentication tokens
* File upload validation
* Protection against XSS and injection attacks

---

# Technologies

Main technologies used:

* ASP.NET Core
* Entity Framework Core
* ASP.NET Identity
* SQL Server
* REST API

---

# Future Improvements

Potential future enhancements:

* Portfolio analytics
* Custom domains
* Theme marketplace
* Portfolio export
* SEO tools
* Portfolio templates

---

# Running the Project

1. Clone the repository

```
git clone https://github.com/your-repo/eleganto-backend.git
```

2. Configure database connection in `appsettings.json`

3. Apply migrations

```
dotnet ef database update
```

4. Run the application

```
dotnet run
```

The backend API will be available at:

```
https://localhost:5001
```

---

# Contribution

Contributions are welcome. Please open an issue or submit a pull request to improve the platform.
