# Product Mapping API

A backend application built with **C# and .NET 10** that manages mappings between delivery platform product identifiers and POS products.

The API supports creating and retrieving product mappings, listing mappings with pagination and filters, and resolving incoming delivery platform product identifiers into POS products.

## Architecture

The solution follows **Clean Architecture** principles and is organized into separate projects, each with a specific responsibility.

```text
docs/
├── API Postman Collection
│
TechnicalTest/
│
├── TechnicalTest.Domain/
│   └── Core business entities and rules
│
├── TechnicalTest.Application/
│   └── Use cases, interfaces and application logic
│
├── TechnicalTest.Infrastructure/
│   └── Database access and repository implementations
│
├── TechnicalTest.API/
│   └── HTTP endpoints and application entry point
│
└── TechnicalTest.Tests/
    └── Unit and integration tests
```

### Project Responsibilities

| Layer | Responsibility |
|---|---|
| **Domain** | Contains core business entities, domain rules and business logic. |
| **Application** | Defines application use cases, interfaces and coordinates business operations. |
| **Infrastructure** | Implements persistence, database access and repository interfaces. |
| **API** | Exposes HTTP endpoints and handles incoming requests and responses. |
| **Tests** | Contains unit and integration tests to verify business rules and application behavior. |

### Dependency Flow

The architecture follows the Dependency Inversion Principle, keeping business logic independent of infrastructure details.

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
    Tests -.-> INF
```

The Domain layer has no dependencies on other projects. Infrastructure implements interfaces defined by the Application layer, while the API acts as the entry point and composition root.

## Technology Stack

- **Language:** C#
- **Framework:** .NET 10 / ASP.NET Core
- **Architecture:** Clean Architecture
- **ORM:** Entity Framework Core
- **Database:** SQLite
- **Database Versioning:** EF Core Migrations
- **Unit Testing:** xUnit
- **Mocking:** Moq
- **Integration Testing:** ASP.NET Core WebApplicationFactory
- **API Testing:** Postman

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git

### Clone the repository

```bash
git clone https://github.com/rjmendezl/Product-Mapping-API.git
cd Product-Mapping-API
```

### Restore dependencies

```bash
dotnet restore
```

### Build the solution

```bash
dotnet build
```

### Run the API

```bash
dotnet run --project TechnicalTest.API
```

The API initializes the SQLite database, applies pending migrations, and seeds the initial data when it starts.

The connection string is configured in the API project's application settings. By default, the application uses:

```text
Data Source=product-mapping.db
```

### Running with Docker

The project includes a Dockerfile and a compose.yaml file to simplify building and running the API in containers.

The configuration uses a multi-stage build to separate the compilation process from the runtime environment. It also uses a named Docker volume to preserve SQLite data even when the container is stopped or recreated.

1 - Build and Run

From the repository root, execute:

```
docker compose up --build
```

This command builds the image and starts the API container.

The API will be available at:

```
http://localhost:5250
```

2 - Run in the Background

To start the containers without keeping the terminal occupied:

```
docker compose up -d
```

3 - Check Container Status

```
docker compose ps
```

4 - View Logs

```
docker compose logs -f
```

5 - Stop the Containers

```
docker compose down
```

**SQLite Persistence**

Docker Compose uses a named volume called **product-mapping-data**, mounted at /app/data inside the container.

The database is stored at:

```
/app/data/product-mapping.db
```

This allows data to persist when the container is stopped and recreated.

**Important**: docker compose down does not remove the volume. However, running docker compose down -v removes the associated volumes and, consequently, the persisted SQLite data as well.

## API Endpoints

All endpoints use the `/api/v1/product-mappings` base route.

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/product-mappings` | Creates a product mapping. |
| GET | `/api/v1/product-mappings/{id}` | Retrieves a mapping by its ID. |
| GET | `/api/v1/product-mappings` | Lists mappings with optional filters and pagination. |
| POST | `/api/v1/product-mappings/resolve` | Resolves external product identifiers into POS products. |

### Supported Delivery Providers

The API supports the following providers:

- `UberEats`
- `DoorDash`
- `Grubhub`

### Example: Create a Mapping

**POST** `/api/v1/product-mappings`

```json
{
  "storeId": "STORE-1",
  "provider": "UberEats",
  "externalItemId": "UE-100",
  "posProductId": "P-100"
}
```

A successful request returns `201 Created`.

### Example: Resolve Product Identifiers

**POST** `/api/v1/product-mappings/resolve`

```json
{
  "storeId": "STORE-1",
  "provider": "UberEats",
  "externalItemIds": [
    "UE-100",
    "UE-101",
    "UE-102"
  ]
}
```

The response separates successfully resolved products from missing or unsupported mappings.

### Error Handling

The API uses a consistent error response format:

```json
{
  "errorCode": "DUPLICATE_MAPPING",
  "message": "A mapping with the specified store, provider and external item ID already exists."
}
```

The following HTTP status codes are used:

| Status | Error Code | Description |
|---|---|---|
| 400 | `VALIDATION_ERROR` | Invalid request data. |
| 404 | `MAPPING_NOT_FOUND` | Requested mapping does not exist. |
| 409 | `DUPLICATE_MAPPING` | A mapping with the same key already exists. |
| 422 | `POS_PRODUCT_NOT_FOUND` | The specified POS product does not exist. |
| 422 | `POS_PRODUCT_INACTIVE` | The specified POS product is inactive. |

## Running the Tests

The solution includes unit tests for domain entities and application use cases, along with an API integration test.

Run all tests from the solution root:

```bash
dotnet test
```

The test suite covers:

- Domain entity validation and behavior.
- Duplicate mapping prevention.
- POS product existence and active status validation.
- Product mapping resolution, including unmapped and inactive products.
- API integration using `WebApplicationFactory`, verifying a successful HTTP request and database persistence.

The integration test uses an isolated in-memory SQLite database, so it does not modify the development database.

### Concurrency Test

A dedicated integration test was added to verify the behavior when two concurrent requests attempt to create exactly the same mapping.

The test uses a temporary file-based SQLite database and sends both requests in parallel.

The expected result is:

- One request receives 201 Created.
- The other request receives 409 Conflict.

Only one record is persisted for that combination of store, provider, and external product identifier.

This test verifies that SQLite's immediate transaction mechanism prevents duplicate mappings from being created by concurrent requests, without relying on unique indexes in the database.

## Design Decisions and Assumptions

### Architecture and separation of responsibilities

The application follows Clean Architecture to keep business rules independent of database and HTTP implementation details.

For example, the Domain layer does not check whether a POS product exists or is active. That validation belongs in the Application layer because it requires querying another entity through a repository.

### Delivery Provider enum

Delivery providers are represented using an enum rather than unrestricted strings.

This restricts the application to the supported providers and avoids inconsistent provider values throughout the system.

### Duplicate mapping prevention and concurrency

The mapping key consists of:

`StoreId + Provider + ExternalItemId`

A mapping with the same combination cannot be created more than once.

The repository exposes a `TryAddAsync` operation rather than relying on a separate existence check followed by an insert.

A separate check and insert could introduce a race condition when concurrent requests attempt to create the same mapping.

To handle this, the SQLite implementation uses an **immediate write transaction**. It acquires the database write lock before checking for an existing mapping and keeps the check-and-insert operation within the same transaction.

SQLite allows only one active writer at a time. Consequently, concurrent write operations are serialized, allowing a subsequent request to detect a mapping committed by an earlier request.

This approach satisfies the concurrency requirement without relying on unique database indexes.

### Domain-specific exceptions

The Application layer uses specific exceptions for different business outcomes rather than throwing generic exceptions.

For example:

| Exception | HTTP Status | Error Code |
|---|---|---|
| `DuplicateProductMappingException` | 409 | `DUPLICATE_MAPPING` |
| `PosProductNotFoundException` | 422 | `POS_PRODUCT_NOT_FOUND` |
| `PosProductInactiveException` | 422 | `POS_PRODUCT_INACTIVE` |

This allows the API middleware to translate application errors into consistent HTTP responses.

### POS product deletion behavior

The mapping-to-product relationship uses `DeleteBehavior.Restrict`.

This prevents a POS product from being deleted while mappings still reference it, preserving historical mapping records.

### Store ID length

The assessment does not specify a maximum length for `StoreId`.

A maximum of 100 characters was introduced as a design decision to establish a predictable boundary for store identifiers and maintain consistency across the application.

The constraint is enforced at the Domain, API, and database levels.

### API and Application request models

API request models and Application request DTOs are intentionally separate.

The API models define what clients can send over HTTP, while Application DTOs define what the use cases need to execute.

The controller translates between these models, keeping HTTP-specific concerns outside the Application layer.

### Dependency injection and service lifetimes

Application use cases, repositories, and the database context are registered using scoped lifetimes.

This gives each HTTP request its own scoped services and allows repositories to share the same `AppDbContext` within that request.

### Database and dependency management

SQLite was selected as the persistence solution for this assessment because it provides lightweight relational storage without requiring a separate database server.

EF Core migrations are used to manage database schema changes.

EF Core packages are kept on compatible versions, and NuGet package auditing is used to identify dependency vulnerabilities. Dependencies are updated to patched servicing releases when available.

## Continuous Integration

The repository includes a GitHub Actions workflow located at:

```
.github/workflows/dotnet.yml
```

The workflow automatically executes the following steps:

1. Checks out the repository.
2. Configures .NET 10.
3. Restores dependencies.
4. Builds the solution using the Release configuration.
5. Runs the automated tests.

It runs whenever code is pushed or pull requests are opened targeting the main and development branches. It can also be triggered manually from GitHub Actions.

## Possible Improvements

Given additional development time, I would consider:

- **Authentication and authorization:** Protect endpoints and introduce appropriate access controls.
- **User interface:** Add a simple interface for managing mappings and reviewing unresolved products.
- **Observability:** Improve structured logging, metrics, and operational diagnostics.
- **Containerization:** Add Docker support to simplify deployment and environment setup.
- **Additional testing:** Expand automated testing around concurrent requests and database-specific behavior.

## AI Tools Used

**ChatGPT** was used as a development assistance tool throughout the implementation.

It helped with understanding .NET and Entity Framework Core concepts, discussing architectural decisions, reviewing implementation approaches, troubleshooting issues, and preparing documentation.

All implementation decisions and code were reviewed and validated during development.