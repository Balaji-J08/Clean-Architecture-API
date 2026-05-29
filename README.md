# Clean Architecture API - ASP.NET Core Web API

## 📋 Overview

A comprehensive, production-ready implementation of **Clean Architecture** principles in ASP.NET Core Web API. This project demonstrates best practices for building scalable, testable, and maintainable applications.

## 🏗️ Architecture Layers

### 1. **Domain Layer** (`src/CleanArchitectureAPI.Domain`)
- Core business entities
- Business rules and logic
- No external dependencies
- Contains: Entities, Value Objects, Interfaces, Enums

### 2. **Application Layer** (`src/CleanArchitectureAPI.Application`)
- Use cases and business logic orchestration
- CQRS pattern implementation (Commands & Queries)
- DTOs and mappings
- Validators and exception handling

### 3. **Infrastructure Layer** (`src/CleanArchitectureAPI.Infrastructure`)
- External dependencies (Database, Email, APIs)
- Entity Framework Core configurations
- Repository implementations
- Services (JWT, Email, Logging)

### 4. **Presentation Layer** (`src/CleanArchitectureAPI.Presentation`)
- REST API Controllers
- Middleware and Filters
- Dependency Injection configuration
- API documentation (Swagger)

## 📁 Project Structure

```
Clean-Architecture-API/
├── src/
│   ├── CleanArchitectureAPI.Domain/
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   ├── Interfaces/
│   │   └── Enums/
│   ├── CleanArchitectureAPI.Application/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── DTOs/
│   │   ├── Mappings/
│   │   ├── Validators/
│   │   ├── Features/
│   │   │   ├── Users/
│   │   │   │   ├── Commands/
│   │   │   │   ├── Queries/
│   │   │   │   └── Events/
│   │   │   └── Products/
│   │   └── Exceptions/
│   ├── CleanArchitectureAPI.Infrastructure/
│   │   ├── Persistence/
│   │   ├── Services/
│   │   ├── Configurations/
│   │   └── ExternalApis/
│   └── CleanArchitectureAPI.Presentation/
│       ├── Controllers/
│       ├── Middleware/
│       ├── Filters/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   ├── CleanArchitectureAPI.UnitTests/
│   ├── CleanArchitectureAPI.IntegrationTests/
│   └── CleanArchitectureAPI.ArchitectureTests/
├── CleanArchitectureAPI.sln
└── README.md
```

## 🚀 Quick Start

### Prerequisites
- .NET 7.0 or higher
- SQL Server or SQLite
- Visual Studio 2022 or VS Code

### Setup Instructions

1. **Clone the repository**
   ```bash
   git clone https://github.com/Balaji-J08/Clean-Architecture-API.git
   cd Clean-Architecture-API
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection**
   - Edit `src/CleanArchitectureAPI.Presentation/appsettings.json`
   - Update `DefaultConnection` string

4. **Apply migrations**
   ```bash
   dotnet ef database update --project src/CleanArchitectureAPI.Infrastructure --startup-project src/CleanArchitectureAPI.Presentation
   ```

5. **Run the application**
   ```bash
   dotnet run --project src/CleanArchitectureAPI.Presentation
   ```

6. **Access Swagger UI**
   - Navigate to: `https://localhost:7001/swagger`

## 📦 Key Dependencies

- **MediatR** - CQRS pattern implementation
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Entity Framework Core** - ORM
- **Serilog** - Logging
- **Swashbuckle** - Swagger/OpenAPI
- **BCrypt.Net** - Password hashing
- **xUnit** - Unit testing
- **Moq** - Mocking library
- **FluentAssertions** - Assertion library

## 🛠️ API Endpoints

### Users
- `POST /api/users` - Create user
- `GET /api/users/{id}` - Get user by ID
- `GET /api/users` - Get all users
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Products
- `POST /api/products` - Create product
- `GET /api/products/{id}` - Get product by ID
- `GET /api/products` - Get all products
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

## ✅ Best Practices Implemented

- ✅ **Dependency Injection** - IoC Container pattern
- ✅ **SOLID Principles** - Single Responsibility, Open/Closed, etc.
- ✅ **CQRS Pattern** - Command Query Responsibility Segregation
- ✅ **Repository Pattern** - Data access abstraction
- ✅ **Unit of Work** - Transaction management
- ✅ **Validation** - FluentValidation with MediatR pipeline
- ✅ **Exception Handling** - Custom middleware and filters
- ✅ **Logging** - Structured logging with Serilog
- ✅ **Entity Framework Configurations** - Fluent API configurations
- ✅ **AutoMapper** - DTO mapping
- ✅ **Unit Tests** - xUnit with Moq
- ✅ **Integration Tests** - Full stack testing
- ✅ **Architecture Tests** - NetArchTest compliance

## 🧪 Running Tests

```bash
# Unit Tests
dotnet test tests/CleanArchitectureAPI.UnitTests

# Integration Tests
dotnet test tests/CleanArchitectureAPI.IntegrationTests

# All Tests
dotnet test

# With Coverage
dotnet test /p:CollectCoverage=true
```

## 📚 Project Structure Details

### Domain Layer Files
- `Entities/` - Core business entities (User, Product)
- `ValueObjects/` - Immutable value objects (Email, Money)
- `Interfaces/` - Domain interfaces
- `Enums/` - Business enums (UserRole)

### Application Layer Files
- `Features/Users/Commands/` - User creation, update, delete
- `Features/Users/Queries/` - User retrieval
- `Features/Users/Events/` - Domain events
- `DTOs/` - Data transfer objects
- `Validators/` - FluentValidation validators
- `Services/` - Application services
- `Exceptions/` - Custom exceptions

### Infrastructure Layer Files
- `Persistence/Repositories/` - Repository implementations
- `Persistence/ApplicationDbContext.cs` - EF Core context
- `Persistence/Configurations/` - Entity configurations
- `Services/` - External service implementations
- `ExternalApis/` - Third-party API integrations

### Presentation Layer Files
- `Controllers/` - API controllers
- `Middleware/` - Custom middleware
- `Filters/` - Action filters
- `Program.cs` - Dependency injection & startup

## 🔐 Security Features

- JWT Token authentication
- Password hashing with BCrypt
- Input validation
- CORS configuration
- Exception handling

## 📖 Learning Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [Dependency Injection in ASP.NET Core](https://docs.microsoft.com/aspnet/core/fundamentals/dependency-injection)

## 🤝 Contributing

Contributions are welcome! Please follow these guidelines:
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👤 Author

**Balaji-J08**
- GitHub: [@Balaji-J08](https://github.com/Balaji-J08)

## 📞 Support

For questions or issues, please open an issue on GitHub.

---

**Happy Coding! 🎉**
