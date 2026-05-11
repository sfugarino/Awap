# Wap API - Clean Architecture with FastEndpoints

A modern Web API project built with Clean Architecture principles and FastEndpoints framework.

## Project Structure

```
Wap/
├── src/
│   ├── Api/                    # Web API layer (FastEndpoints)
│   │   ├── Endpoints/          # API endpoints
│   │   ├── Program.cs          # Application entry point
│   │   └── appsettings.json    # Configuration
│   ├── Application/            # Application layer (use cases)
│   │   ├── Commands/           # CQRS Commands
│   │   ├── DTOs/               # Data Transfer Objects
│   │   ├── Interfaces/         # Application interfaces
│   │   ├── Queries/            # CQRS Queries
│   │   └── Validators/         # FluentValidation validators
│   ├── Core/                   # Domain layer
│   │   ├── Entities/           # Domain entities
│   │   └── Events/             # Domain events
│   └── Infrastructure/         # Infrastructure layer
│       ├── Data/               # EF Core DbContext
│       └── Repositories/       # Repository implementations
├── Wap.sln                     # Solution file
├── Dockerfile                  # Docker configuration
├── docker-compose.yml          # Docker Compose configuration
└── README.md                   # This file
```

## Architecture

This project follows Clean Architecture principles with the following layers:

- **Core**: Domain entities and business logic
- **Application**: Use cases, commands, queries, and DTOs
- **Infrastructure**: Data access, external services, and implementations
- **Api**: FastEndpoints web API layer

## Features

- ✅ Clean Architecture with separation of concerns
- ✅ FastEndpoints framework for minimal API endpoints
- ✅ CQRS pattern with MediatR
- ✅ FluentValidation for request validation
- ✅ EF Core with SQL Server
- ✅ Swagger/OpenAPI documentation
- ✅ Serilog logging
- ✅ Health checks
- ✅ Docker support
- ✅ Repository pattern

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- SQL Server 2022+ or Docker
- Visual Studio 2022+ or VS Code

### Running Locally

1. Restore dependencies:
```bash
dotnet restore
```

2. Update the connection string in `src/Api/appsettings.json` to point to your SQL Server instance.

3. Run migrations (if applicable):
```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

4. Run the application:
```bash
dotnet run --project src/Api
```

The API will be available at `http://localhost:5000` (or the port specified in your configuration).

### Running with Docker

1. Build and start the services:
```bash
docker-compose up -d
```

2. The API will be available at `http://localhost:8080`
3. SQL Server will be available at `localhost:1433`

### API Endpoints

- `GET /api/products` - List all products with pagination
- `GET /api/products/{id}` - Get a product by ID
- `POST /api/products` - Create a new product
- `PUT /api/products/{id}` - Update a product
- `DELETE /api/products/{id}` - Delete a product
- `GET /health` - Health check endpoint
- `GET /health/ready` - Readiness check endpoint

## Technologies Used

- [.NET 9.0](https://dotnet.microsoft.com/)
- [FastEndpoints](https://fast-endpoints.com/)
- [MediatR](https://github.com/jbogard/MediatR)
- [FluentValidation](https://github.com/FluentValidation/FluentValidation)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Serilog](https://serilog.net/)
- [Docker](https://www.docker.com/)

## Contributing

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the LICENSE file for details.
