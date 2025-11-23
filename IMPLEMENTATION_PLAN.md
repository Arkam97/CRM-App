# CRM Application - Implementation Plan

## Project Overview
Building a full-stack CRM application with .NET Core backend and Blazor standalone frontend, following DDD principles.

## Architecture Overview

```
CRM-App/
├── CRM.Backend/              # .NET Core Web API
│   ├── Domain/               # Domain entities (DDD)
│   ├── Data/                 # DbContext, EF Core
│   ├── Repositories/         # Repository layer
│   ├── Services/             # Service layer (business logic)
│   ├── Controllers/          # API endpoints
│   └── DTOs/                 # Data Transfer Objects
├── CRM.Frontend/             # Blazor Standalone
│   ├── Components/           # Blazor components
│   ├── Services/             # API client services
│   └── Models/               # View models
└── docker-compose.yml        # SQL Server container
```

## Task Breakdown

### Phase 1: Project Setup & Infrastructure

#### 1.1 Backend Project Setup
- Create .NET Core Web API project (`CRM.Backend`)
- Install NuGet packages:
  - `Microsoft.EntityFrameworkCore`
  - `Microsoft.EntityFrameworkCore.SqlServer`
  - `Microsoft.EntityFrameworkCore.Tools`
  - `Microsoft.EntityFrameworkCore.Design`

#### 1.2 Frontend Project Setup
- Create Blazor Standalone project (`CRM.Frontend`)
- Install NuGet packages:
  - `MudBlazor`
  - `Microsoft.AspNetCore.Components.WebAssembly.HttpClient`

#### 1.3 Docker Configuration
- Create `docker-compose.yml` for SQL Server
- Configure SQL Server container with:
  - Port mapping (1433:1433)
  - SA password
  - Volume for data persistence

#### 1.4 Configuration Files
- Backend `appsettings.json`:
  - Connection string for SQL Server
  - CORS settings
- Frontend configuration for API base URL

---

### Phase 2: Domain Layer (DDD)

#### 2.1 Customer Entity Model
Create `Customer.cs` with 10 fields:
```csharp
- AccountId (int, Primary Key, Auto-generated)
- FirstName (string, Required)
- LastName (string, Required)
- Email (string, Required, Unique)
- PhoneNumber (string, Optional)
- Address (string, Optional)
- City (string, Optional)
- State (string, Optional)
- Country (string, Optional)
- DateCreated (DateTime, Auto-generated)
```

#### 2.2 DbContext
- Create `ApplicationDbContext.cs`
- Configure Customer entity:
  - Primary key
  - Required fields
  - Unique constraint on Email
  - Default value for DateCreated

#### 2.3 DTOs
- `CustomerDto.cs` - For API responses
- `CreateCustomerDto.cs` - For creating customers
- `UpdateCustomerDto.cs` - For updating customers

---

### Phase 3: Repository Layer

#### 3.1 Repository Interface
- `ICustomerRepository.cs` with methods:
  - `GetAllAsync()`
  - `GetByIdAsync(int id)`
  - `GetByEmailAsync(string email)`
  - `CreateAsync(Customer customer)`
  - `UpdateAsync(Customer customer)`
  - `DeleteAsync(int id)`

#### 3.2 Repository Implementation
- `CustomerRepository.cs`
- Implement all interface methods
- Use DbContext for data access

---

### Phase 4: Service Layer

#### 4.1 Service Interface
- `ICustomerService.cs` with methods:
  - `GetAllCustomersAsync()`
  - `GetCustomerByIdAsync(int id)`
  - `CreateCustomerAsync(CreateCustomerDto dto)`
  - `UpdateCustomerAsync(int id, UpdateCustomerDto dto)`
  - `DeleteCustomerAsync(int id)`

#### 4.2 Service Implementation
- `CustomerService.cs`
- Business logic:
  - Validate required fields
  - Check email uniqueness
  - Map DTOs to entities
  - Handle exceptions

---

### Phase 5: Backend API Layer

#### 5.1 Customer Controller
- `CustomersController.cs` with endpoints:
  - `GET /api/customers` - Get all customers
  - `GET /api/customers/{id}` - Get customer by ID
  - `POST /api/customers` - Create customer
  - `PUT /api/customers/{id}` - Update customer
  - `DELETE /api/customers/{id}` - Delete customer

#### 5.2 Dependency Injection Setup
- Register in `Program.cs`:
  - DbContext (with connection string)
  - Repository (scoped)
  - Service (scoped)

#### 5.3 CORS Configuration
- Configure CORS policy for frontend origin
- Allow GET, POST, PUT, DELETE methods

---

### Phase 6: Database Setup

#### 6.1 EF Core Migration
- Create initial migration: `InitialCreate`
- Migration should create Customer table with all fields

#### 6.2 Apply Migration
- Update database on application startup or manually
- Verify table creation in SQL Server

---

### Phase 7: Frontend Setup

#### 7.1 MudBlazor Configuration
- Install MudBlazor package
- Add MudBlazor services in `Program.cs`
- Add MudBlazor CSS and JS in `index.html` or `_Imports.razor`

#### 7.2 HTTP Client Setup
- Configure HttpClient in `Program.cs`
- Set base address to backend API URL

#### 7.3 Dependency Injection
- Register frontend services (CustomerService)

---

### Phase 8: Frontend UI Components

#### 8.1 Customer Service (Frontend)
- `CustomerService.cs`:
  - Methods to call backend API
  - Handle HTTP requests/responses
  - Error handling

#### 8.2 Customer List Component
- `CustomerList.razor`:
  - Display customers in MudBlazor table
  - Show all 10 fields
  - Add "Add New Account" button
  - Add "Edit" button per row
  - Add "Delete" button per row

#### 8.3 Add/Edit Dialog Component
- `CustomerDialog.razor`:
  - MudBlazor dialog component
  - Form with all customer fields
  - Validation for required fields
  - Email format validation
  - Save/Cancel buttons

#### 8.4 Inline Editing
- Implement edit mode in table rows
- Allow direct editing of fields
- Save/Cancel buttons per row

#### 8.5 Delete Confirmation
- MudBlazor dialog for delete confirmation
- Show customer name before deletion
- Confirm/Cancel buttons

#### 8.6 Form Validation
- Required field validation (FirstName, LastName, Email)
- Email format validation
- Display validation messages
- Disable submit if invalid

---

### Phase 9: Error Handling & Validation

#### 9.1 Backend Error Handling
- Try-catch blocks in controller
- Return appropriate HTTP status codes:
  - 400 Bad Request (validation errors)
  - 404 Not Found (customer not found)
  - 409 Conflict (duplicate email)
  - 500 Internal Server Error
- Return error messages in response

#### 9.2 Frontend Error Handling
- Handle API errors in service
- Display error messages using MudBlazor snackbar
- Show validation errors in forms
- Handle network errors gracefully

---

### Phase 10: Testing & Finalization

#### 10.1 End-to-End Testing
- Test Create: Add new customer with all fields
- Test Read: View customer list and details
- Test Update: Edit existing customer
- Test Delete: Remove customer
- Test Validation: Try invalid data (duplicate email, missing required fields)

#### 10.2 Database Verification
- Verify data persistence in SQL Server
- Check auto-generated fields (AccountId, DateCreated)
- Verify unique constraint on Email

#### 10.3 Final Checks
- Ensure application compiles without errors
- Verify all dependencies are included
- Test application startup
- Verify Docker SQL Server connection

---

## Technical Stack Summary

### Backend
- .NET Core 8.0 (or latest LTS)
- Entity Framework Core
- SQL Server (Docker)
- ASP.NET Core Web API

### Frontend
- Blazor Standalone (WebAssembly or Server)
- MudBlazor UI components
- HTTP Client for API communication

### Infrastructure
- Docker & Docker Compose
- SQL Server Container

---

## File Structure (Detailed)

```
CRM-App/
├── CRM.Backend/
│   ├── Domain/
│   │   └── Customer.cs
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── Repositories/
│   │   ├── ICustomerRepository.cs
│   │   └── CustomerRepository.cs
│   ├── Services/
│   │   ├── ICustomerService.cs
│   │   └── CustomerService.cs
│   ├── DTOs/
│   │   ├── CustomerDto.cs
│   │   ├── CreateCustomerDto.cs
│   │   └── UpdateCustomerDto.cs
│   ├── Controllers/
│   │   └── CustomersController.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── CRM.Frontend/
│   ├── Components/
│   │   ├── CustomerList.razor
│   │   └── CustomerDialog.razor
│   ├── Services/
│   │   └── CustomerService.cs
│   ├── Models/
│   │   └── CustomerModel.cs
│   ├── Program.cs
│   ├── App.razor
│   └── wwwroot/
│
├── docker-compose.yml
└── README.md
```

---

## Development Workflow

1. **Setup Phase**: Create projects, install packages, configure Docker
2. **Domain Phase**: Create entities and DbContext
3. **Data Access Phase**: Implement repository layer
4. **Business Logic Phase**: Implement service layer
5. **API Phase**: Create controllers and configure DI
6. **Database Phase**: Create and apply migrations
7. **Frontend Setup**: Configure MudBlazor and HTTP client
8. **UI Phase**: Build components and implement CRUD UI
9. **Polish Phase**: Add error handling and validation
10. **Testing Phase**: End-to-end testing and verification

---

## Key Implementation Notes

### DDD Principles
- **Domain Layer**: Pure business entities, no dependencies
- **Repository Layer**: Data access abstraction
- **Service Layer**: Business logic and validation
- **API Layer**: Thin controllers, delegate to services

### Dependency Injection
- Register all layers in `Program.cs`
- Use scoped lifetime for repositories and services
- Use singleton for DbContext (or scoped, depending on requirements)

### Validation
- Backend: Validate in service layer before database operations
- Frontend: Client-side validation for better UX
- Both: Validate email uniqueness, required fields

### Error Handling
- Use try-catch in controllers
- Return appropriate HTTP status codes
- Provide meaningful error messages
- Handle exceptions gracefully in frontend

---

## Next Steps

Once this plan is approved, we'll proceed with implementation following the phases outlined above. Each phase will be implemented sequentially, with testing at each stage to ensure functionality before moving forward.

