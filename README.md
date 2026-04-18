# Datachip API - Clean Architecture Web API

An ASP.NET Core Web API built with Clean Architecture, CQRS, MediatR, and Entity Framework Core.

## Project Structure

```
CleanArchitectureAssignment/
├── API.Layer/              — Controllers, middleware, configuration
├── Application.Layer/      — Commands, queries, DTOs, validators, mappings
├── Domain.Layer/           — Entities, value objects, interfaces
├── Infrastructure.Layer/   — EF Core DbContext, repositories, migrations
```

## Tech Stack

- .NET 9.0
- Entity Framework Core + SQL Server
- MediatR (CQRS)
- FluentValidation + ValidationBehavior pipeline
- AutoMapper
- JWT Authentication with RBAC
- Swagger UI

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server (LocalDB or SQL Express)

### Setup

1. Clone the repository
   ```bash
   git clone https://github.com/marsimjob/CleanArchitectureAssignment.git
   ```
2. Update the connection string in `API.Layer/appsettings.json` if needed
3. Apply migrations
   ```bash
   dotnet ef database update --project Infrastructure.Layer --startup-project API.Layer
   ```
4. Run the API
   ```bash
   dotnet run --project API.Layer
   ```
5. Open Swagger UI at `https://localhost:7143/swagger`

## API Endpoints

### Auth

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | None | Register a new user |
| POST | `/api/auth/login` | None | Login and receive JWT token |

### DataComponent

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/datacomponent` | None | Get all data components |
| GET | `/api/datacomponent/{id}` | None | Get data component by ID |
| POST | `/api/datacomponent` | Authenticated | Create a data component |
| PATCH | `/api/datacomponent/{id}` | Admin | Update a data component |
| DELETE | `/api/datacomponent/{id}` | Admin | Delete a data component |

### Datachip

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/api/datachip` | None | Get all datachips |
| GET | `/api/datachip/{id}` | None | Get datachip by ID |
| POST | `/api/datachip` | Authenticated | Create a datachip |
| PATCH | `/api/datachip/{id}` | Admin | Update a datachip |
| DELETE | `/api/datachip/{id}` | Admin | Delete a datachip |

## Architecture Highlights

- **CQRS** — Commands and queries are separated in the Application layer
- **MediatR** — All controller actions dispatch requests through MediatR
- **Repository Pattern** — Generic `IRepository<T>` interface with EF Core implementations
- **AutoMapper** — Entities are never exposed directly; DTOs are used for all responses
- **FluentValidation** — Validators run automatically via a MediatR `ValidationBehavior` pipeline
- **JWT + RBAC** — Two roles (Admin, User) control endpoint access via claims
- **Value Objects** — `StorageCapacity` (Amount + Unit) modeled as an owned type
- **Soft Delete** — Delete operations set `IsActive = false` instead of removing records

## Authentication

1. Register: `POST /api/auth/register` with `{ "username": "...", "password": "...", "role": "Admin" }`
2. Login: `POST /api/auth/login` with `{ "username": "...", "password": "..." }`
3. Copy the returned JWT token
4. In Swagger, click "Authorize" and enter the token
5. Protected endpoints are now accessible
