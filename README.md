# Technical Test

A backend application built with **C# and .NET 10**, following Clean Architecture principles.

## Architecture

The solution is organized into four separate projects, each responsible for a specific part of the application.

```text
TechnicalTest/
│
├── TechnicalTest.Domain/
│   └── Core business entities and rules
│
├── TechnicalTest.Application/
│   └── Use cases, interfaces and application logic
│
├── TechnicalTest.Infrastructure/
│   └── Data persistence and external implementations
│
├── TechnicalTest.API/
│   └── HTTP endpoints and application entry point
│
└── TechnicalTest.Tests/
    └── Unit and integration tests
```

### Project Responsibilities

| Layer | Responsibility |
| --- | --- |
| **Domain** | Contains core business entities, domain rules and business logic. |
| **Application** | Defines application use cases, interfaces and coordinates business operations. |
| **Infrastructure** | Implements persistence, database access and external dependencies. |
| **API** | Exposes HTTP endpoints and handles incoming requests and responses. |
| **Tests** | Contains unit and integration tests to verify business rules, application behavior, and API endpoints. |

### Dependency Flow

The architecture follows the Dependency Inversion Principle, keeping business logic independent of external infrastructure.

```mermaid
flowchart TD
    API[API] --> APP[Application]
    API --> INF[Infrastructure]
    INF --> APP
    INF --> DOM[Domain]
    APP --> DOM
    Tests -.-> API
    Tests -.-> DOM
    Tests -.-> APP
```

The Domain layer has no dependencies on other projects. Infrastructure implements interfaces defined by the Application layer.

## Technology Stack

- **Language:** C#
- **Framework:** .NET 10 / ASP.NET Core
- **Architecture:** Clean Architecture
- **ORM:** Entity Framework Core
- **Database:** SQLite
- **Database Versioning:** EF Core Migrations
- **API Testing:** Postman

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git

### Build the solution

```bash
dotnet build
```

### Run the API

```bash
dotnet run --project TechnicalTest.API
```
