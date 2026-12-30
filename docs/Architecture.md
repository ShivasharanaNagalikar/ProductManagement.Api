# Product Management API – Architecture

## 1. Project Overview

Product Management API is a RESTful Web API developed using ASP.NET Core .NET 10.

The application provides CRUD operations to manage product information using Microsoft SQL Server as its database.

The project follows a simple **Layered Architecture** to maintain separation of concerns and make the application easy to understand, test, and maintain.

## 2. Technology Stack

| Area | Technology |
|---|---|
| Programming Language | C# |
| Framework | ASP.NET Core .NET 10 |
| API Style | RESTful Web API |
| Database | Microsoft SQL Server |
| Database Management | SQL Server Management Studio (SSMS) |
| ORM | Entity Framework Core |
| Database Approach | Database First |
| API Documentation | Swagger / OpenAPI |
| IDE | Visual Studio 2026 |
| Automated Testing | xUnit |
| Version Control | Git and GitHub |

## 3. Architecture

The application follows a layered architecture.

### Request Flow

Controller → Service → DbContext → SQL Server

### Layer Responsibilities

**1. Controller Layer**
- Handles incoming HTTP requests.
- Accepts and validates request data.
- Calls the appropriate service methods.
- Returns appropriate HTTP responses.

**2. Service Layer**
- Contains business logic.
- Implements product-related operations.
- Communicates with the database through Entity Framework Core.
- Exposes functionality through service interfaces.

**3. Data Access Layer**
- Uses Entity Framework Core DbContext.
- Communicates with SQL Server.
- Manages database entities and operations.

**4. Database Layer**
- SQL Server stores product information.
- Database schema is created and maintained using SSMS.
- Entity Framework Core uses the existing database schema through Database First scaffolding.

## 4. Proposed Project Structure

```text
ProductManagement.Api/
│
├── src/
│   └── ProductManagement.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── Entities/
│       ├── DTOs/
│       ├── Services/
│       ├── Properties/
│       ├── Program.cs
│       ├── appsettings.json
│       └── ProductManagement.Api.csproj
│
├── tests/
│   └── ProductManagement.Api.Tests/
│
├── database/
│   └── DatabaseSetup.sql
│
├── docs/
│   ├── Architecture.md
│   └── DevelopmentDecisions.md
│
├── ProductManagement.sln
├── README.md
└── .gitignore
```

## 5. Dependency Injection

The application uses built-in ASP.NET Core Dependency Injection.

- `IProductService` is registered with `ProductService`.
- `ProductDbContext` is registered using a scoped lifetime.
- Services are registered using a scoped lifetime.

## 6. API Functionality

The API supports the following operations:

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | /api/products | Create a product |
| GET | /api/products | Retrieve all products |
| GET | /api/products/{id} | Retrieve a product by ID |
| PUT | /api/products/{id} | Update a product |
| DELETE | /api/products/{id} | Delete a product |

## 7. Engineering Principles

The implementation follows:

- Separation of Concerns
- Single Responsibility Principle
- Dependency Inversion Principle
- Interface-based programming
- Asynchronous database operations
- DTO-based request and response handling
- Centralized exception handling

## 8. Scope

The initial version focuses on product CRUD functionality, database integration, validation, API documentation, and automated testing.

Additional features will be considered separately after completing the initial version.s