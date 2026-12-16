# Smart Factory Equipment Monitoring Platform

**STY-1004 Software Development Capstone Project**  
**Jacqueline Warner-Smith**

## Project Overview

The Smart Factory Equipment and Monitoring Platform is a C#/.NET application designed to manage industrial equipment, record telemetry measurements, configure operating limits, and maintain equipment service histories.

The platform uses a layered architecture to separate business rules, application services, database operations, and user-facing interfaces.

It includes an ASP.NET Core Web API, an MVC web interface, SQL Server persistence, automated tests, and Docker Compose containerization.

## Features

### Device Management
- Register new industrial devices.
- View registered devices.
- Update device lifecycle statuses.
- Enforce valid status transitions.
- Validate device serial numbers.

### Telemetry Monitoring
- Record telemetry measurements.
- View recorded measurements.
- Associate measurements with individual devices.
- Retrieve device-specific telemetry through the API.

### Alert Rules
- Create operating-limit rules for devices.
- Define minimum and maximum operating values.
- View configured alert rules.
- Reject invalid operating ranges.

### Maintenance Management
- Record equipment maintenance activities.
- Track maintenance dates and technicians.
- Store maintenance notes.
- View maintenance histories.

## Technology Stack

| Component | Technology |
|---|---|
| Programming language | C# |
| Framework | .NET 11 |
| API | ASP.NET Core Web API |
| Web interface | ASP.NET Core MVC |
| Database | Microsoft SQL Server |
| Data access | Entity Framework Core |
| API documentation | Swagger / OpenAPI |
| Automated testing | MSTest |
| Repository testing | SQLite in-memory |
| API integration testing | WebApplicationFactory and SQLite |
| Containerization | Docker and Docker Compose |
| Version control | Git and GitHub |

## Solution Structure

The solution contains seven projects.

| Project | Responsibility |
|---|---|
| IoTPlatform.Domain | Business entities, the SerialNumber value object, lifecycle rules, and domain exceptions |
| IoTPlatform.Application | DTOs, repository interfaces, and application services |
| IoTPlatform.Infrastructure | EF Core DbContext, repositories, migrations, and seed loader |
| IoTPlatform.API | REST API endpoints and Swagger documentation |
| IoTPlatform.Web | MVC controllers, Razor views, and user interface |
| IoTPlatform.UnitTests | Domain and repository tests |
| IoTPlatform.IntegrationTests | Automated API integration tests |

### Core Domain Entities

The platform manages four entities:

1. **DeviceAsset:** Represents registered industrial equipment.
2. **TelemetryMetric:** Represents a measurement recorded for a device.
3. **AlertRule:** Defines operating limits for a device.
4. **MaintenanceLog:** Records maintenance activities performed on equipment.

## Running the Platform with Docker

Docker Compose is the recommended way to run the complete platform.

It starts three services:

- SQL Server database
- ASP.NET Core Web API
- ASP.NET Core MVC website

### Prerequisites

Install:

- Git
- Docker Desktop with Docker Compose

Make sure Docker Desktop is running before proceeding.

### Step 1: Clone the Repository

Open PowerShell or another terminal and run:

```powershell
git clone https://github.com/freakyladymoonbeam/STY-1004-Capstone-Project.git
```

Navigate into the repository:

```powershell
cd STY-1004-Capstone-Project
```

### Step 2: Configure the Database Password

The repository includes a `.env.example` file.

Create a new file named `.env` in the repository root.

Copy the contents of `.env.example` into `.env`.

Replace the example password with a strong password:

```dotenv
MSSQL_SA_PASSWORD=ReplaceWithYourOwnStrongPassword
```

Use a password containing at least eight characters and a combination of uppercase letters, lowercase letters, numbers, and symbols.

The `.env` file is excluded from Git through `.gitignore`.

**Do not commit database passwords or other credentials to the repository.**

### Step 3: Start the Platform

From the repository root, run:

```powershell
docker compose up --build
```

Docker Compose will:

1. Build the API image.
2. Build the MVC application image.
3. Start SQL Server.
4. Wait for SQL Server to become healthy.
5. Start the API and apply pending EF Core migrations.
6. Start the MVC application.

The first startup may take longer because Docker must download images and initialize SQL Server.

Leave the terminal running while using the platform.

### Step 4: Open the Website

Once the containers have started, open:

**MVC Dashboard:** http://localhost:5287

The homepage provides navigation to:

- Device Management
- Telemetry Monitoring
- Alert Rules
- Maintenance History

The API is available at:

**API Base Address:** http://localhost:5139

**Note:** The API does not have a homepage, so opening the base address directly may display a "Page Not Found" error. This is expected behaviour.

To verify that the API is working, open the following endpoint:

**DeviceAssets Endpoint:** http://localhost:5139/api/DeviceAssets

This returns a JSON array containing registered devices. If the database is empty, then response will be [].

**Swagger / OpenAPI:** Swagger UI is available at http://localhost:5139/swagger  only when running the API locally in the Development environment. Docker Compose runs the API in Production mode, so Swagger UI is disabled by default. This does not indicate an issue with the API.

### Step 5: Stop the Platform

Press `Ctrl + C` in the terminal running Docker Compose.

To remove the stopped containers and network, run:

```powershell
docker compose down
```

The SQL Server database is stored in a named Docker volume and is preserved when containers are recreated.

**Important:** Running `docker compose down --volumes` removes the database volume and its stored data. Do not use that option if you want to preserve your records.

## Running Automated Tests

The solution includes automated domain, repository, and API integration tests.

### Prerequisites

Install the .NET 11 SDK.

From the repository root, run:

```powershell
dotnet build
```

Then run:

```powershell
dotnet test
```

At the latest verified checkpoint, the solution had **83 passing automated tests**:

| Test Category | Tests |
|---|---:|
| Domain and repository tests | 45 |
| SerialNumber value-object tests | 8 |
| API integration tests | 30 |
| Total | 83 |

Repository and API integration tests use isolated SQLite in-memory databases rather than the development SQL Server database.

## Business Rules

### Device Serial Numbers

Device serial numbers must match the following format:

`DEV-12345`

The format requires the `DEV-` prefix followed by five digits.

### Device Lifecycle

Supported lifecycle transitions include:

- Registered to Active
- Active to Maintenance
- Active to Retired
- Maintenance to Active
- Maintenance to Retired

Invalid transitions are rejected by the Domain layer.

### Alert Rule Validation

Alert rules must satisfy:

- Minimum value greater than zero
- Maximum value greater than zero
- Minimum value less than maximum value

Invalid operating limits are rejected with descriptive error messages.

## Architecture

The MVC interface communicates with the Web API rather than accessing the database directly.

The API uses application services, which coordinate repository operations and invoke domain entities.

The Domain layer is responsible for enforcing business rules.

The Infrastructure layer handles persistence through Entity Framework Core and SQL Server.

This separation helps keep business logic independent of the user interface and database implementation.

## Database

The platform uses Microsoft SQL Server with Entity Framework Core.

The initial migration creates:

- DeviceAssets
- TelemetryMetrics
- AlertRules
- MaintenanceLogs

The database includes primary keys, foreign keys, indexes, and a unique index for device serial numbers.

When running through Docker Compose, the API automatically applies pending EF Core migrations.

## Project Documentation

The `Documentation` folder contains:

- The Architecture Blueprint PDF (V1 and the current V2), containing the system overview, domain model diagram, and entity relationship diagram.
- The Technical Report PDF, containing the key design decisions, test summary, and contribution log.
- The Smart Factory Equipment Management System PowerPoint Presentation, to be presented in class.

## Development Notes

This project was developed for the STY-1004 Software Development Capstone.

The implementation emphasizes:
- Layered architecture
- Separation of concerns
- Domain-driven business validation
- Relational persistence
- Automated testing
- Containerized deployment
- Maintainable C# code