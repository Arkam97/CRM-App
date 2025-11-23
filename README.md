# CRM Application

A full-stack CRM application built with .NET Core and Blazor, following Domain-Driven Design (DDD) principles.

## Features

- ✅ Full CRUD operations for customer accounts
- ✅ SQL Server database with Entity Framework Core
- ✅ RESTful API backend
- ✅ Modern Blazor WebAssembly frontend with MudBlazor
- ✅ Form validation and error handling
- ✅ Inline editing capabilities
- ✅ Delete confirmation dialogs

## Architecture

The application follows DDD principles with clear separation of concerns:

- **Domain Layer**: Customer entity model
- **Data Layer**: Entity Framework Core DbContext
- **Repository Layer**: Data access abstraction
- **Service Layer**: Business logic and validation
- **API Layer**: RESTful endpoints
- **Frontend**: Blazor WebAssembly with MudBlazor UI components

## Prerequisites

- .NET 9.0 SDK
- Docker Desktop (for SQL Server)
- Visual Studio 2022 or VS Code

## Setup Instructions

### 1. Start SQL Server Container

```bash
docker-compose up -d
```

This will start SQL Server on port 1433 with:
- Database: CRMDB
- Username: sa
- Password: YourStrong@Passw0rd

### 2. Apply Database Migrations

Navigate to the backend project and apply migrations:

```bash
cd CRM.Backend
dotnet ef database update
```

### 3. Run the Backend API

```bash
cd CRM.Backend
dotnet run
```

The API will be available at:
- HTTPS: https://localhost:7107
- HTTP: http://localhost:5170

### 4. Run the Frontend

In a new terminal:

```bash
cd CRM.Frontend
dotnet run
```

The frontend will be available at:
- HTTPS: https://localhost:7281
- HTTP: http://localhost:5028

## API Endpoints

- `GET /api/customers` - Get all customers
- `GET /api/customers/{id}` - Get customer by ID
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `DELETE /api/customers/{id}` - Delete customer

## Customer Model

Each customer account has the following fields:

1. AccountId (int) - Auto-generated primary key
2. FirstName (string) - Required
3. LastName (string) - Required
4. Email (string) - Required, unique
5. PhoneNumber (string) - Optional
6. Address (string) - Optional
7. City (string) - Optional
8. State (string) - Optional
9. Country (string) - Optional
10. DateCreated (DateTime) - Auto-generated

## Project Structure

```
CRM-App/
├── CRM.Backend/          # .NET Core Web API
│   ├── Controllers/      # API endpoints
│   ├── Data/            # DbContext
│   ├── Domain/          # Domain entities
│   ├── DTOs/            # Data Transfer Objects
│   ├── Repositories/    # Repository layer
│   └── Services/        # Service layer
├── CRM.Frontend/         # Blazor WebAssembly
│   ├── Components/      # Blazor components
│   ├── Models/          # View models
│   ├── Pages/           # Blazor pages
│   └── Services/        # API client services
└── docker-compose.yml    # SQL Server configuration
```

## Technologies Used

- **Backend**: .NET 9.0, ASP.NET Core Web API, Entity Framework Core 9.0
- **Frontend**: Blazor WebAssembly, MudBlazor 8.15.0
- **Database**: SQL Server 2022 (Docker)
- **Architecture**: Domain-Driven Design (DDD)

## Development Notes

- The application uses dependency injection throughout
- Repository pattern for data access
- Service layer for business logic
- Comprehensive error handling
- Form validation on both client and server
- CORS configured for frontend-backend communication
