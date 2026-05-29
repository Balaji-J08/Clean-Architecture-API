# Getting Started Guide

## Prerequisites

- .NET 7.0 SDK or higher
- Visual Studio 2022, Visual Studio Code, or Rider
- SQL Server (LocalDB for development)
- Git

## Installation Steps

### 1. Clone the Repository

```bash
git clone https://github.com/Balaji-J08/Clean-Architecture-API.git
cd Clean-Architecture-API
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Configure Database Connection

Edit `src/CleanArchitectureAPI.Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CleanArchitectureDB;Trusted_Connection=true;Encrypt=false;"
  }
}
```

**Options:**
- **SQL Server LocalDB:** `Server=(localdb)\mssqllocaldb;Database=CleanArchitectureDB;Trusted_Connection=true;`
- **SQL Server Express:** `Server=.;Database=CleanArchitectureDB;User Id=sa;Password=YourPassword;`
- **Azure SQL Database:** `Server=your-server.database.windows.net;Database=CleanArchitectureDB;User Id=your-user;Password=YourPassword;`

### 4. Create Database

The database will be automatically created on first run, or you can manually run:

```bash
cd src/CleanArchitectureAPI.Presentation
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run --project src/CleanArchitectureAPI.Presentation
```

The API will be available at: `https://localhost:7001`

### 6. Access Swagger UI

Navigate to: `https://localhost:7001/swagger`

## Project Structure

```
Clean-Architecture-API/
├── src/
│   ├── CleanArchitectureAPI.Domain/           # Core business logic
│   ├── CleanArchitectureAPI.Application/      # Use cases & orchestration
│   ├── CleanArchitectureAPI.Infrastructure/   # Data access & external services
│   └── CleanArchitectureAPI.Presentation/     # API endpoints
├── tests/
│   ├── CleanArchitectureAPI.UnitTests/        # Unit tests
│   └── CleanArchitectureAPI.IntegrationTests/ # Integration tests
├── README.md                                   # Project overview
├── ARCHITECTURE.md                             # Detailed architecture guide
└── GETTING_STARTED.md                          # This file
```

## Running Tests

### All Tests
```bash
dotnet test
```

### Unit Tests Only
```bash
dotnet test tests/CleanArchitectureAPI.UnitTests
```

### Integration Tests Only
```bash
dotnet test tests/CleanArchitectureAPI.IntegrationTests
```

### With Code Coverage
```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## API Endpoints

### Users

#### Create User
```http
POST /api/users
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "SecurePassword123!",
  "role": "User"
}
```

**Response (201 Created):**
```json
{
  "id": 1
}
```

#### Get User by ID
```http
GET /api/users/{id}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "role": "User",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null,
  "isActive": true
}
```

#### Get All Users
```http
GET /api/users
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@example.com",
    "role": "User",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null,
    "isActive": true
  }
]
```

## Environment Variables

Optionally set environment variables for configuration:

```bash
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__DefaultConnection="Server=localhost;Database=CleanArchitectureDB;..."
```

## Troubleshooting

### Issue: Database connection fails

**Solution:**
1. Verify SQL Server is running
2. Check connection string in `appsettings.json`
3. Run `dotnet ef database update` to create database

### Issue: Port 7001 already in use

**Solution:**
Edit `Properties/launchSettings.json` and change the port number

### Issue: NuGet package restore fails

**Solution:**
1. Clear NuGet cache: `dotnet nuget locals all --clear`
2. Restore packages: `dotnet restore`

### Issue: EF Core migrations not found

**Solution:**
```bash
cd src/CleanArchitectureAPI.Infrastructure
dotnet ef migrations add InitialCreate --project ../CleanArchitectureAPI.Infrastructure --startup-project ../CleanArchitectureAPI.Presentation
```

## Next Steps

1. **Understand the Architecture:** Read `ARCHITECTURE.md`
2. **Explore the Code:** Start with `Features/Users/`
3. **Write Tests:** Add tests in `tests/` folders
4. **Add New Features:** Follow the pattern for creating commands/queries
5. **Deploy:** Use CI/CD pipeline (GitHub Actions, Azure DevOps)

## Development Workflow

### Adding a New Feature

1. **Create Domain Entity** (if needed)
   ```csharp
   // Domain/Entities/NewEntity.cs
   public class NewEntity : BaseEntity { ... }
   ```

2. **Create DTOs**
   ```csharp
   // Application/DTOs/NewEntityDto.cs
   public class NewEntityDto { ... }
   ```

3. **Create Commands/Queries**
   ```csharp
   // Application/Features/NewEntity/Commands/CreateNewEntityCommand.cs
   public class CreateNewEntityCommand : IRequest<int> { ... }
   ```

4. **Create Handlers**
   ```csharp
   // Application/Features/NewEntity/Commands/CreateNewEntityCommandHandler.cs
   public class CreateNewEntityCommandHandler : IRequestHandler<CreateNewEntityCommand, int> { ... }
   ```

5. **Create Controller**
   ```csharp
   // Presentation/Controllers/NewEntitiesController.cs
   public class NewEntitiesController : BaseController { ... }
   ```

6. **Write Tests**
   ```csharp
   // tests/CleanArchitectureAPI.UnitTests/Features/NewEntity/
   public class CreateNewEntityCommandHandlerTests { ... }
   ```

## Useful Commands

```bash
# Build
dotnet build

# Run
dotnet run --project src/CleanArchitectureAPI.Presentation

# Test
dotnet test

# Database migrations
dotnet ef migrations add <MigrationName> --project src/CleanArchitectureAPI.Infrastructure --startup-project src/CleanArchitectureAPI.Presentation
dotnet ef database update --project src/CleanArchitectureAPI.Infrastructure --startup-project src/CleanArchitectureAPI.Presentation

# Clean
dotnet clean

# Format code
dotnet format
```

## Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [MediatR GitHub](https://github.com/jbogard/MediatR)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)

## Getting Help

- Check the `ARCHITECTURE.md` for design patterns
- Review existing feature implementations in `Features/`
- Create an issue on GitHub
- Consult the official documentation links above

---

**Happy Coding! 🚀**
