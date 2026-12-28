# 🍽️ RestaurantBookingAPI

[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-13.0-239120?style=flat-square&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4?style=flat-square)](https://docs.microsoft.com/en-us/ef/core/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC292B?style=flat-square&logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![Authentication](https://img.shields.io/badge/Auth-JWT%20Bearer-black?style=flat-square&logo=json-web-tokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/API%20Docs-Swagger%20%2F%20OpenAPI-85EA2D?style=flat-square&logo=swagger)](https://swagger.io/)

A modern, high-performance RESTful API for online restaurant discovery, table reservations, and restaurant management built with **ASP.NET Core (.NET 10)**, **Entity Framework Core**, and **SQL Server**.

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Key Features](#-key-features)
- [Architecture & Design Patterns](#-architecture--design-patterns)
- [Tech Stack](#-tech-stack)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Configuration](#configuration)
  - [Database Setup](#database-setup)
  - [Running the Project](#running-the-project)
- [API Endpoints Overview](#-api-endpoints-overview)
- [Docker & Cloud Deployment (Render)](#-docker--cloud-deployment-render)
- [Security & Authentication](#-security--authentication)
- [Frontend Integration (CORS)](#-frontend-integration-cors)
- [License](#-license)

---

## 🌟 Overview

**RestaurantBookingAPI** serves as the backend engine for a full-scale restaurant reservation platform. It powers customer reservations, owner administration, geolocation coordinates, verified customer reviews & owner replies, AI-powered review sentiment analysis (OpenRouter), payment processing, image management, email notifications, and background maintenance workflows with secure role-based access, containerized via Docker for Render deployment.

---

## ✨ Key Features

### 🔐 Authentication & User Management
- **Role-Based Access Control (RBAC)**: `Customer`, `RestaurantOwner`, and `Admin` roles.
- **Secure Password Hashing**: Cryptographic password hashing and salt verification (`PasswordService`).
- **JWT Bearer Authentication**: Claims-based token authentication with configurable expiration.
- **Forgot & Reset Password**: Multi-step OTP verification delivered via SMTP email (`MailKit`).
- **Terms & Legal Acceptance**: Enforces acceptance tracking of legal documents/terms during registration (`LegalDocuments`).
- **Automated Inactivity Deactivation**: Background service (`UserInactivityService`) running scheduled checks to deactivate users idle for 30+ days.

### 🏢 Restaurant & Table Management
- **Restaurant Profile & Geolocation**: Manage details including address, `Latitude`/`Longitude` coordinates (`DECIMAL(9,6)` precision with paired range validation and coordinate-preservation on updates), contact info, published rating summaries (`AverageRating`, `TotalReviews`), and active status.
- **Cuisine Mapping**: Categorize restaurants with many-to-many cuisine relationships.
- **Table Capacity Management**: Track restaurant tables, guest capacities, and availability statuses.
- **Operating Hours**: Define operational days and shift timings per restaurant.
- **Media Gallery & Menus**: Multi-part file upload (up to 5 MB per image, 10 MB request limit) for restaurant banners and food menus, backed by **SkiaSharp** (`SKCodec` / `SKBitmap`) magic-byte validation and format verification, with static serving from `wwwroot`.

### 📅 Reservation & Booking Engine
- **Availability Checker**: Real-time table availability search filtering by date, time, and party size.
- **Conflict Prevention**: Concurrent booking collision avoidance and automated validation (`BookingConflictException`).
- **Lifecycle Management**: Booking status transitions (`Pending`, `Confirmed`, `Cancelled`, `Completed`) — including owner confirmation and post-dining completion endpoints.
- **Owner & Customer Portals**: Customers view and manage their personal reservations; owners view restaurant-specific incoming bookings and confirm, cancel, or complete them.

### ⭐ Reviews, Replies & AI Sentiment Analysis
- **Verified Customer Reviews**: Customers can rate (`1–5`) and review restaurants only for `Completed` bookings, with public review feeds and aggregated rating summaries.
- **Owner Review Replies**: Restaurant owners can view all reviews for their restaurants and post/update replies.
- **AI Review Analysis (OpenRouter)**: Structured sentiment analysis (`Positive`, `Negative`, `Neutral`, `Mixed`) via `OpenRouterAIService`, extracting aspect-level sentiments (`Food`, `Service`, `Ambience`, `Pricing`), textual evidence, main complaints, suggestions, and validated confidence scores.

### 💳 Payments & Customer Perks
- **Payment Processing**: Payment initiation, status tracking, and demo mock transaction processing for reservations.
- **Customer Wishlist**: Save favorite dining spots to personal bookmarks.
- **Owner Dashboard**: Analytical metrics for restaurant owners (total bookings, revenue, upcoming visits).

---

## 🏛️ Architecture & Design Patterns

- **Clean Layered Architecture**: Clear separation of concerns between Controllers, Services, Repositories, and Data Models.
- **Repository Pattern**: Abstracted database access using generic and domain-specific interfaces (`IRepository` / `Repositories`).
- **Service Layer**: Business logic, transactional validation, and domain orchestration (`IServices` / `Services`).
- **Standardized API Envelope**: Unified response schema (`ApiResponse<T>`) for consistent HTTP outputs across all endpoints.
- **Global Error Handling**: Custom `ExceptionHandlingMiddleware` catching uncaught exceptions and returning structured error payloads.
- **Validation Pipeline**: Dedicated service-level domain validators (`RestaurantValidator`, `BookingValidator`, etc.).
- **Background Worker**: `IHostedService` background worker for background periodic cleanup tasks.

---

## 💻 Tech Stack

| Technology | Purpose |
|---|---|
| **.NET 10 (C# 13)** | Web API runtime and language |
| **ASP.NET Core Web API** | HTTP controller routing and middleware pipeline |
| **Entity Framework Core 10** | Object-Relational Mapper (ORM) |
| **Microsoft SQL Server / LocalDB** | Primary relational database |
| **Microsoft.AspNetCore.Authentication.JwtBearer** | JWT authentication & authorization |
| **Swashbuckle / Microsoft.AspNetCore.OpenApi** | Interactive OpenAPI / Swagger UI documentation |
| **MailKit** | SMTP email delivery for OTP verification |
| **SkiaSharp (+ Linux NativeAssets)** | Cross-platform image validation, format inspection, and decoding (Linux Docker compatible) |
| **OpenRouter API (`HttpClient`)** | AI-powered review sentiment & aspect confidence analysis |
| **Docker & Render Blueprint** | Multi-stage container builds and cloud deployment |
| **Microsoft.Data.Sqlite** | GeoPackage and SQLite inspection support |

---

## 📂 Project Structure

```text
RestaurantBookingAPI/
├── Common/                  # Standardized response envelopes (ApiResponse, ApiResponseHelper)
├── Controllers/             # REST API Controller endpoints
│   ├── AITestController.cs
│   ├── AuthController.cs
│   ├── BookingController.cs
│   ├── CuisineController.cs
│   ├── CustomerController.cs
│   ├── LegalDocumentsController.cs
│   ├── OperatingHourControllercs.cs
│   ├── OwnerDashboardController.cs
│   ├── PaymentController.cs
│   ├── RestaurantController.cs
│   ├── RestaurantMediaController.cs
│   ├── RestaurantReviewController.cs
│   ├── RestaurantTableController.cs
│   └── WishlistController.cs
├── DTOs/                    # Request/Response DTOs (e.g., DTOs/AI/ for OpenRouter review analysis)
├── Database/                # EF Core AppDbContext
│   └── AppDbContext.cs
├── Exceptions/              # Custom application exceptions (NotFound, BadRequest, BookingConflict)
├── IRepository/             # Repository interfaces
├── IServices/               # Service layer contracts
├── Middleware/              # Custom middlewares (ExceptionHandlingMiddleware, UserActivityMiddleware)
├── Models/                  # Domain entities, review models, and Request/Response models
├── Properties/              # Launch profiles and environment configuration
├── Repositories/            # EF Core & stored-procedure repository implementations
├── Security/                # Password hashing and JWT generation services
├── Services/                # Business logic, AI integration, image storage & Hosted services
├── Validation/              # Input and business logic validators
├── wwwroot/                 # Uploaded media assets (restaurants, menus)
├── .dockerignore            # Docker build context exclusions
├── appsettings.json         # Base configuration (ignored in git; use env vars/user-secrets)
├── Dockerfile               # Multi-stage .NET 10 container build for Render
├── OsmDataInspector.cs      # Spatial GeoPackage data inspector utility
├── Program.cs               # Application entry point, DI container, /health & middleware setup
├── render.yaml              # Render Blueprint deployment configuration
├── RestaurantBookingAPI.csproj
└── RestaurantBookingAPI.http # Sample HTTP requests for testing
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [SQL Server](https://www.microsoft.com/sql-server) or [SQL Server Express / LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- [Visual Studio 2022 / 2026](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/) with C# Dev Kit

### Configuration

Update your database connection string and JWT keys in `appsettings.json` (or via .NET User Secrets / environment variables):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=RestaurantBookingDB_SP;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "RestaurantBookingAPI",
    "Audience": "RestaurantBookingClient",
    "Key": "YOUR_STRONG_SECRET_KEY_HERE"
  },
  "EmailSettings": {
    "SenderEmail": "your-email@example.com",
    "AppPassword": "your-app-password"
  },
  "OpenRouter": {
    "ApiKey": "your-openrouter-api-key"
  }
}
```

> **Tip:** `appsettings.json` and `.env` are excluded via `.gitignore`. In development, store secrets like `EmailSettings:AppPassword`, `Jwt:Key`, and `OpenRouter:ApiKey` using `dotnet user-secrets` or `.env`. In production, configure them via environment variables.

### Database Setup

1. Ensure your SQL Server instance is running.
2. Apply database migrations or run the SQL initialization scripts in the `Database/` folder:
   ```bash
   dotnet ef database update
   ```
   *(Or execute the provided SQL scripts against your target database)*

### Running the Project

From the project root directory, run:

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the API
dotnet run
```

By default, the application will launch on:
- **HTTP**: `http://localhost:5074`
- **HTTPS**: `https://localhost:7033`
- **Swagger UI**: `https://localhost:7033/swagger` or `http://localhost:5074/swagger`

---

## 📡 API Endpoints Overview

### Health Check
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/health` | Public | Lightweight liveness probe returning `{ "status": "healthy" }` |

### Authentication (`/api/auth`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | Public | Register a new customer |
| `POST` | `/api/auth/register-restaurant-owner` | Public | Register owner and primary restaurant |
| `POST` | `/api/auth/login` | Public | Authenticate user and receive JWT token |
| `POST` | `/api/auth/forgot-password` | Public | Send password reset OTP to email |
| `POST` | `/api/auth/verify-reset-otp` | Public | Verify reset OTP code |
| `POST` | `/api/auth/reset-password` | Public | Update password using verified OTP token |

### Restaurants (`/api/restaurants`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/restaurants` | Public | List active restaurants (includes coordinates & review summary) |
| `GET` | `/api/restaurants/{id}` | Public | Get restaurant details by ID |
| `POST` | `/api/restaurants` | Admin, Owner | Create a new restaurant (with optional `Latitude`/`Longitude`) |
| `PUT` | `/api/restaurants/{id}` | Admin, Owner | Update restaurant details (supports optional `?updateCoordinates=true\|false`) |
| `DELETE` | `/api/restaurants/{id}` | Admin | Remove restaurant |
| `GET` | `/api/restaurants/my-restaurants` | RestaurantOwner | Get restaurants owned by current user |
| `GET` | `/api/restaurants/my-restaurants/{id}`| RestaurantOwner | Get specific owned restaurant |
| `POST` | `/api/restaurants/my-restaurants` | RestaurantOwner | Create restaurant under current owner |
| `PUT` | `/api/restaurants/my-restaurants/{id}`| RestaurantOwner | Update owned restaurant (supports optional `?updateCoordinates=true\|false`) |
| `DELETE` | `/api/restaurants/my-restaurants/{id}`| RestaurantOwner | Delete owned restaurant |

### Media Management (`/api/restaurants/{restaurantId}`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/restaurants/{id}/images` | Public | Get restaurant images |
| `POST` | `/api/restaurants/{id}/images` | RestaurantOwner | Upload restaurant image (multipart/form-data) |
| `DELETE` | `/api/restaurants/{id}/images/{imageId}` | RestaurantOwner | Delete restaurant image |
| `PUT` | `/api/restaurants/{id}/images/{imageId}/primary` | RestaurantOwner | Set image as primary thumbnail |
| `GET` | `/api/restaurants/{id}/menu-images` | Public | Get restaurant menu images |
| `POST` | `/api/restaurants/{id}/menu-images` | RestaurantOwner | Upload menu image |
| `DELETE` | `/api/restaurants/{id}/menu-images/{imageId}` | RestaurantOwner | Delete menu image |

### Bookings & Reservations (`/api/bookings`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/bookings/availability` | Public | Check table availability |
| `GET` | `/api/bookings/my-bookings` | Customer | Get customer's booking history |
| `GET` | `/api/bookings/{id}` | Customer | Get booking details |
| `POST` | `/api/bookings` | Customer | Create a new reservation |
| `PUT` | `/api/bookings/{id}` | Customer | Update reservation |
| `POST` | `/api/bookings/{id}/cancel` | Customer | Cancel a booking |
| `GET` | `/api/bookings/my-restaurant-bookings` | RestaurantOwner | Get bookings for owned restaurants (filterable by restaurant, status, date range) |
| `GET` | `/api/bookings/my-restaurant-bookings/{id}` | RestaurantOwner | Get single booking for owned restaurant |
| `POST` | `/api/bookings/{id}/confirm` | RestaurantOwner | Owner confirms reservation (also `/owner-confirm`) |
| `POST` | `/api/bookings/{id}/owner-cancel` | RestaurantOwner | Owner rejects/cancels reservation |
| `POST` | `/api/bookings/{id}/complete` | RestaurantOwner | Owner marks confirmed booking as `Completed` |

### Reviews & Replies (`/api/reviews`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/reviews` | Customer | Submit verified review for a `Completed` booking |
| `GET` | `/api/reviews/restaurant/{restaurantId}` | Public | Get published reviews for a restaurant |
| `GET` | `/api/reviews/restaurant/{restaurantId}/summary` | Public | Get rating summary and distribution for a restaurant |
| `GET` | `/api/reviews/owner/restaurant/{restaurantId}` | RestaurantOwner | View all reviews (including moderated statuses) for owned restaurant |
| `PUT` | `/api/reviews/owner/{reviewId}/reply` | RestaurantOwner | Create or update owner reply on a review |

### AI Review Analysis (`/api/ai-test`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/ai-test/generate` | Dev / Test | Send a test prompt to OpenRouter AI |
| `POST` | `/api/ai-test/analyze-review` | Dev / Test | Analyze a review and return structured aspect sentiments & confidence scores |

### Payments (`/api/payments`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/payments/initiate/{bookingId}` | Customer | Initiate payment for reservation |
| `GET` | `/api/payments/history` | Customer | View personal transaction history |
| `GET` | `/api/payments/{paymentId}` | Customer | Get single payment record |
| `POST` | `/api/payments/{paymentId}/process-demo` | Customer | Simulate payment transaction completion |

### Owner Dashboard (`/api/owner/dashboard` or `/api/owner-dashboard`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/owner/dashboard` | RestaurantOwner, Admin | View performance metrics, counts, and revenue |

### Other Endpoints
- **Cuisines**: `GET /api/cuisines` - List supported cuisine categories.
- **Operating Hours**: `GET/POST/PUT/DELETE /api/operating-hours` - Manage shifts and daily operating schedules.
- **Restaurant Tables**: `GET/POST/PUT/DELETE /api/restaurant-tables` - Manage table counts, numbers, and capacities.
- **Customer Profiles**: `GET/PUT /api/customers/me` - Profile view and updates.
- **Wishlist**: `GET/POST/DELETE /api/wishlist` - Manage favorite restaurants.
- **Legal Documents**: `GET /api/legal-documents/terms` - Fetch latest terms and conditions.

---

## 🐳 Docker & Cloud Deployment (Render)

The project includes a multi-stage [Dockerfile](Dockerfile) and a Render Blueprint ([render.yaml](render.yaml)) for containerized deployment:

- **Base Images**: `mcr.microsoft.com/dotnet/sdk:10.0` (build) → `mcr.microsoft.com/dotnet/aspnet:10.0` (runtime)
- **Port Handling**: Honors Render's injected `PORT` environment variable (defaults to `10000`)
- **Upload Storage**: Pre-creates writable `/app/wwwroot/uploads/restaurants` and `/app/wwwroot/uploads/menus` directories for the non-root `$APP_UID` user (attach a Render persistent disk if media must persist across deploys)
- **Health Check**: Configured on `GET /health`
- **Required Production Environment Variables**:
  - `ConnectionStrings__DefaultConnection` (External SQL Server connection string)
  - `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`
  - `EmailSettings__SenderEmail`, `EmailSettings__AppPassword`
  - `OpenRouter__ApiKey`

Build and test the container locally:

```bash
docker build -t restaurant-booking-api .
docker run -p 10000:10000 -e ConnectionStrings__DefaultConnection="..." -e Jwt__Key="..." restaurant-booking-api
```

---

## 🔒 Security & Authentication

All protected endpoints require a JWT token supplied in the HTTP `Authorization` header:

```http
Authorization: Bearer <your-jwt-token>
```

In the Swagger UI, click the **Authorize** button at the top right and enter your Bearer token to test authenticated routes.

---

## 🌐 Frontend Integration (CORS)

The API includes a pre-configured CORS policy (`AngularDevelopment`) enabling requests from:
- `http://localhost:4200` (Default Angular development server)

Custom CORS policies can be adjusted in [Program.cs](Program.cs).

---

## 📄 License

This project is licensed under the [MIT License](LICENSE) (or proprietary as specified by the project owner).
