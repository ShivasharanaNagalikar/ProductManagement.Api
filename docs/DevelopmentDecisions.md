# Product Management API – Development Decisions

This document records the important technical decisions made during the development of Product Management API.

## 1. Framework Selection

**Decision:** ASP.NET Core .NET 10.

**Reason:**
- Modern .NET platform.
- Built-in dependency injection.
- Support for RESTful API development.
- Asynchronous programming support.
- Strong integration with Entity Framework Core.

## 2. Database Selection

**Decision:** Microsoft SQL Server.

**Reason:**
- Relational database suitable for structured product information.
- Supports constraints, primary keys, identity columns, and transactions.
- Familiar development environment through SSMS.

## 3. Database Approach

**Decision:** Database First.

**Reason:**
- Database schema is created before application development.
- Entity Framework Core scaffolds entity classes and DbContext from the existing database.
- Provides practical experience working with an existing database.

## 4. Architecture Selection

**Decision:** Layered Architecture.

**Reason:**
- Clear separation of responsibilities.
- Easier maintenance and testing.
- Avoids unnecessary architectural complexity for a small project.

## 5. Repository Pattern

**Decision:** No separate Repository or Unit of Work abstraction in the initial version.

**Reason:**
- Entity Framework Core DbContext already provides data access, change tracking, and Unit-of-Work-like functionality.
- A separate abstraction would introduce unnecessary complexity for the current scope.
- The service layer will communicate directly with DbContext.

## 6. DTO Usage

**Decision:** Separate DTOs from database entities.

**Reason:**
- Prevents direct exposure of database entities through API endpoints.
- Allows request and response contracts to evolve independently.
- Provides better control over incoming and outgoing data.

## 7. Dependency Injection

**Decision:** Use built-in ASP.NET Core Dependency Injection.

**Reason:**
- Supports loosely coupled components.
- Simplifies unit testing.
- Avoids external dependencies for basic service registration.

## 8. Asynchronous Programming

**Decision:** Use async/await for database operations.

**Reason:**
- Avoids blocking request-processing threads during database I/O.
- Improves application scalability under concurrent requests.

## 9. Validation

**Decision:** Use Data Annotations and service-level business validation.

**Reason:**
- Data Annotations handle basic request validation.
- Service-level validation handles business rules.
- Database constraints provide an additional layer of data integrity.

## 10. Exception Handling

**Decision:** Use centralized exception handling with ProblemDetails.

**Reason:**
- Consistent error responses.
- Avoids repeating exception-handling logic across controllers.
- Improves API maintainability.

## 11. Logging

**Decision:** Use the built-in ILogger abstraction.

**Reason:**
- Native ASP.NET Core integration.
- Supports structured logging.
- Avoids introducing an additional logging framework unnecessarily.

## 12. Testing

**Decision:** Use xUnit for automated tests.

**Reason:**
- Supports unit testing of service-layer functionality.
- Helps verify application behavior as features evolve.
- Keeps testing separate from the API project.

## 13. Explicitly Deferred Decisions

The following are not part of the initial implementation:

- Generic Repository Pattern
- Separate Unit of Work abstraction
- CQRS and MediatR
- Microservices
- Authentication and Authorization
- Caching
- API versioning
- Docker and CI/CD

These may be considered as future enhancements based on actual requirements.

---

**Guiding principle:** Keep the initial implementation simple, maintainable, testable, and aligned with industry practices without introducing unnecessary abstractions.