# Clean Architecture Implementation Guide

## Overview

This document provides a detailed guide to the Clean Architecture implementation in the ASP.NET Core Web API project.

## Architecture Layers

### 1. Domain Layer (Core)

**Location:** `src/CleanArchitectureAPI.Domain/`

**Purpose:** Contains the core business logic and entities independent of external dependencies.

**Components:**
- **Entities:** Core domain objects (User, Product)
- **Value Objects:** Immutable objects representing concepts
- **Interfaces:** Domain-level contracts
- **Enums:** Business enumerations (UserRole)

**Key Principles:**
- No external dependencies
- Pure business logic
- Framework agnostic

### 2. Application Layer (Use Cases)

**Location:** `src/CleanArchitectureAPI.Application/`

**Purpose:** Orchestrates domain logic and external dependencies.

**Components:**
- **Commands:** Write operations (CQRS pattern)
- **Queries:** Read operations (CQRS pattern)
- **Handlers:** MediatR handlers for commands and queries
- **DTOs:** Data Transfer Objects for API communication
- **Validators:** FluentValidation validators
- **Services:** Application services
- **Interfaces:** Application-level contracts (IRepository, IUnitOfWork)
- **Exceptions:** Custom application exceptions

**Key Principles:**
- Implements business use cases
- Depends on Domain layer
- Contains validation and mapping logic
- No UI or external framework knowledge

### 3. Infrastructure Layer (External Dependencies)

**Location:** `src/CleanArchitectureAPI.Infrastructure/`

**Purpose:** Handles external dependencies and infrastructure concerns.

**Components:**
- **DbContext:** Entity Framework Core context
- **Repositories:** Data access implementations
- **Configurations:** EF Core entity configurations
- **Services:** External service implementations (Email, JWT, etc.)
- **Unit of Work:** Transaction management

**Key Principles:**
- Implements repository pattern
- Manages database access
- Handles external APIs and services
- Can be replaced without affecting domain or application layers

### 4. Presentation Layer (UI/API)

**Location:** `src/CleanArchitectureAPI.Presentation/`

**Purpose:** Exposes the application through REST API endpoints.

**Components:**
- **Controllers:** API endpoints
- **Middleware:** Request/response processing
- **Filters:** Cross-cutting concerns
- **Program.cs:** Dependency injection configuration
- **appsettings.json:** Configuration

**Key Principles:**
- Handles HTTP requests/responses
- Uses dependency injection
- Contains no business logic
- Depends on Application layer only

## Design Patterns Used

### 1. CQRS (Command Query Responsibility Segregation)

**Location:** `Application/Features/Users/`

- **Commands:** For write operations (CreateUserCommand, UpdateUserCommand)
- **Queries:** For read operations (GetUserByIdQuery, GetAllUsersQuery)
- **Handlers:** MediatR handlers process commands and queries

**Benefits:**
- Clear separation of read and write logic
- Scalability
- Easier testing and maintenance

**Example:**
```csharp
// Command
public class CreateUserCommand : IRequest<int> { ... }

// Handler
public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, int> { ... }

// Usage in Controller
var userId = await _mediator.Send(command, cancellationToken);
```

### 2. Repository Pattern

**Location:** `Infrastructure/Persistence/Repositories/`

- **BaseRepository:** Generic repository for CRUD operations
- **Specific Repositories:** UserRepository, ProductRepository

**Benefits:**
- Abstraction of data access logic
- Easy to mock in tests
- Database independence

**Example:**
```csharp
public class BaseRepository<T> : IRepository<T> where T : BaseEntity
{
    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    { ... }
}

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    { ... }
}
```

### 3. Unit of Work Pattern

**Location:** `Infrastructure/Persistence/UnitOfWork.cs`

- Manages database transactions
- Ensures consistency across multiple repository operations

**Example:**
```csharp
public class UnitOfWork : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default) { ... }
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default) { ... }
}
```

### 4. Dependency Injection

**Location:** `Program.cs`

- Loose coupling between layers
- Easy testing with mocks
- Flexible configuration

**Example:**
```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### 5. MediatR Pattern

**Location:** `Application/Features/`

- Decouples request senders from handlers
- Supports middleware/pipelines
- Validation pipeline built-in

**Example:**
```csharp
var userId = await _mediator.Send(new CreateUserCommand
{
    FirstName = "John",
    Email = "john@example.com",
    Password = "Password123!"
}, cancellationToken);
```

## Data Flow

### Create User Flow

```
1. HTTP Request (POST /api/users)
   ↓
2. UsersController (Presentation)
   ↓
3. CreateUserCommand (Application)
   ↓
4. CreateUserCommandValidator (Application)
   ↓
5. CreateUserCommandHandler (Application)
   ↓
6. User Entity (Domain)
   ↓
7. IUserRepository.AddAsync() (Application Interface)
   ↓
8. UserRepository (Infrastructure)
   ↓
9. ApplicationDbContext (Infrastructure)
   ↓
10. SQL Server Database
   ↓
11. HTTP Response (201 Created)
```

## Dependency Flow

```
Presentation → Application ← Infrastructure
                   ↓
                Domain
```

- **Presentation** depends on **Application**
- **Application** depends on **Domain**
- **Infrastructure** depends on **Application** and **Domain**
- **Domain** has no dependencies

## Folder Structure Best Practices

### Domain Layer
```
Domain/
├── Entities/              # Business entities
├── ValueObjects/          # Immutable value objects
├── Interfaces/            # Domain contracts
└── Enums/                 # Business enumerations
```

### Application Layer
```
Application/
├── Interfaces/            # Repository and service contracts
├── Features/              # Organized by feature
│   ├── Users/
│   │   ├── Commands/
│   │   ├── Queries/
│   │   └── Events/
│   └── Products/
│       ├── Commands/
│       ├── Queries/
│       └── Events/
├── DTOs/                  # Data transfer objects
├── Mappings/              # AutoMapper profiles
├── Validators/            # FluentValidation validators
├── Services/              # Application services
└── Exceptions/            # Custom exceptions
```

### Infrastructure Layer
```
Infrastructure/
├── Persistence/
│   ├── Repositories/      # Repository implementations
│   ├── Configurations/    # EF Core configurations
│   ├── ApplicationDbContext.cs
│   └── UnitOfWork.cs
├── Services/              # External services
├── ExternalApis/          # Third-party integrations
└── Configurations/        # Settings
```

### Presentation Layer
```
Presentation/
├── Controllers/           # API endpoints
├── Middleware/            # HTTP middleware
├── Filters/               # Action filters
├── Program.cs             # Startup configuration
└── appsettings.json       # Configuration
```

## Testing Strategy

### Unit Tests
- **Location:** `tests/CleanArchitectureAPI.UnitTests/`
- **Focus:** Individual components in isolation
- **Tools:** xUnit, Moq, FluentAssertions

**Example:**
```csharp
[Fact]
public async Task Handle_WithValidCommand_ReturnsUserId()
{
    // Arrange
    var command = new CreateUserCommand { ... };
    var handler = new CreateUserCommandHandler(
        _mockRepository.Object,
        _mockUnitOfWork.Object,
        _mockLogger.Object
    );

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    result.Should().BeGreaterThan(0);
}
```

### Integration Tests
- **Location:** `tests/CleanArchitectureAPI.IntegrationTests/`
- **Focus:** End-to-end API testing
- **Tools:** WebApplicationFactory, xUnit

**Example:**
```csharp
[Fact]
public async Task CreateUser_WithValidData_ReturnsCreatedResponse()
{
    // Arrange
    var command = new CreateUserCommand { ... };

    // Act
    var response = await _client.PostAsJsonAsync("/api/users", command);

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Created);
}
```

## Configuration & Setup

### Database Connection

**File:** `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CleanArchitectureDB;User Id=sa;Password=YourPassword;"
  }
}
```

### Dependency Injection

**File:** `Program.cs`

```csharp
// DbContext
builder.Services.AddDbContext<ApplicationDbContext>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(...));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

## Best Practices

### 1. Dependency Inversion
- Always depend on abstractions (interfaces)
- Inject dependencies through constructor
- Use dependency injection container

### 2. Single Responsibility
- Each class has one reason to change
- Controllers handle HTTP only
- Services handle business logic
- Repositories handle data access

### 3. Separation of Concerns
- Domain: Business logic only
- Application: Use case orchestration
- Infrastructure: External dependencies
- Presentation: HTTP communication

### 4. SOLID Principles
- **S**ingle Responsibility: One reason to change
- **O**pen/Closed: Open for extension, closed for modification
- **L**iskov Substitution: Derived types are substitutable
- **I**nterface Segregation: Many client-specific interfaces
- **D**ependency Inversion: Depend on abstractions

### 5. Code Organization
- Use meaningful folder structures
- Keep related code together
- Use namespaces consistently
- Follow naming conventions

## Common Pitfalls to Avoid

1. **Mixing concerns:** Don't put business logic in controllers
2. **Tight coupling:** Always depend on interfaces
3. **Circular dependencies:** Ensure proper layer separation
4. **Over-engineering:** Don't create abstractions prematurely
5. **Neglecting tests:** Write tests alongside code
6. **Ignoring validation:** Validate at every layer
7. **Direct database access:** Always use repositories

## Further Learning

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [Dependency Injection](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection)
- [MediatR Documentation](https://github.com/jbogard/MediatR/wiki)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## Conclusion

This Clean Architecture implementation provides a scalable, testable, and maintainable foundation for ASP.NET Core Web API projects. By following the principles outlined in this guide, you can build applications that are easy to understand, modify, and extend.
