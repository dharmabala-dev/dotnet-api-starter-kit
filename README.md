# Developer Onboarding Portal API - .NET Core Boilerplate

This project is a production-ready, API-first .NET Core boilerplate designed to simplify and standardize backend development. It enforces OpenAPI spec compliance, JWT-based authentication, API versioning, observability with Serilog, custom error middleware, and Docker-based deployment all following clean and modular architecture principles.

---

##  Project Objective

To create a standardized API boilerplate that enables modern, secure, observable, and maintainable service-based solutions from day one.

---

##  Requirements and Coverage

| Feature                         | Description |
|---------------------------------|-------------|
| API Contract                    | OpenAPI 3.0 spec defined with path parameters, query strings, and proper response codes for all endpoints. 
| Authentication                  | Secure JWT bearer token authentication. Role-based access implemented. |
| Versioning                      | Supported via URL and request headers (v1 and v2 available). |
| Logging                         | Console + file-based structured logging using Serilog. Correlation ID passed across requests. |
| Error Handling                  | Custom middleware to handle exceptions and return standardized error responses. |
| Swagger UI                      | Interactive UI with version grouping and prefilled bearer token support. |
| Extensibility                   | Clean modular architecture for adding new features, endpoints, and auth strategies. |
| Documentation                   | Includes setup guide, architecture summary, usage guide, and OpenAPI definitions. |
| Deployment                      | Dockerfile and docker-compose with basic nginx proxy support. |

---

## OpenAPI Spec

- Defined in `swagger.yaml`
- Manually authored and validated using Swagger Editor
- Grouped by version in Swagger UI

## Folder Structure

```
APIStarterX/

├── Controllers/
│       AuthController.cs
│       DeveloperController.cs
│
├── Middlewares/
│       ErrorHandlingMiddleware.cs
│       RequestLoggingMiddleware.cs
│
├── Models/
│     Auth/
│      └── LoginRequest.cs
│    Developer/
│       ├── Developer.cs
│       └── DeveloperResponse.cs
│
├── Services/
│       AuthService.cs
│       DeveloperService.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── openapi/
│   └── openapi.yaml
│
├── Properties/
│   └── launchSettings.json
│
 appsettings.json
├── appsettings.Development.json
├── Program.cs
├── Dockerfile
├── docker-compose.yml
├── nginx/
│   └── default.conf
└── .env
```

---

## Endpoints Overview

| Method | URL                     | Description                          | 
|--------|--------------------------|-------------------------------------|
| POST   | `/auth/token`            | Generate JWT token                  | 
| GET    | `/developers`            | Get list of developers              | 
| POST   | `/developers`            | Create a developer profile          | 
| GET    | `/developers/{id}`       | Get developer by ID                 |
| PUT    | `/developers/{id}`       | Update developer info               | 
| DELETE | `/developers/{id}`       | Delete developer                    | 

---

## Authentication and Authorization

### JWT-Based Authentication

Authentication is implemented using **JWT (JSON Web Tokens)** for secure access.

- Login via `/api/v1/auth/token` with valid credentials.
- Returns a token with claims (`sub`, `role`).
- Token passed in header: `Authorization: Bearer <token>`.
----


### Role-Based Authorization

- Roles include: `Admin`, `Developer`
- Controllers/actions are protected using `[Authorize(Roles = "...")]`
- Example: Audit logs only accessible to Admins.


----
## Middleware Implemented

- `ErrorHandlingMiddleware` - Captures unhandled exceptions and returns standardized JSON error responses.
- `RequestLoggingMiddleware` - Logs request data with correlation ID.
- Uses `app.UseMiddleware<>()` in `Program.cs` for pipeline inclusion.


### CorrelationIdMiddleware

- Adds `X-Correlation-ID` to each request.
- Logs are tagged with correlation ID for traceability.


### Error Handling Structure

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred.",
  "traceId": "1234-abcd-xyz"
}
```

- Automatically includes correlation ID in response.
- Custom status codes: `400`, `401`, `403`, `404`, `500`.

| Code | Description |
|------|-------------|
| 400  | Bad request (e.g., validation errors) |
| 401  | Unauthorized (JWT missing or invalid) |
| 403  | Forbidden (insufficient role/rights) |
| 404  | Not Found (invalid ID or missing resource) |
| 500  | Internal Server Error |

---

##  Logging Setup

- Logging via **Serilog** to console and file.
- Correlation ID is generated per request using `X-Correlation-ID` header or created if missing.
- Output Format: `[Timestamp] [Level] [CorrelationId] Message`

- Configured in `Program.cs` using `UseSerilog()`.
- Outputs to both:
  - Console
  - File: `/logs/log-.txt` (rolling logs by date)
- Logs include:
  - Correlation ID
  - Timestamp
  - Log level
  - Message
  - Stack trace (for errors)

Example log output:
```
[2025-08-05 14:20:23 INF] [CID:ad9f...] Request received: GET /developers
```

---

##  Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Docker Desktop
- Visual Studio or VS Code

---

## Local Run

1. Clone the repo:
   ```bash
   git clone <repo-url>
   cd APIStarterX
   ```

2. Setup environment variables in `.env`.

3. Restore and run:
   ```bash
   dotnet restore
   dotnet run
   ```

4. Open Swagger UI at `https://localhost:5001/swagger`.

---

## Docker Setup

### 1. Build and Run

```bash
docker-compose up --build
```

### 2. Access

- API: `http://localhost:8088`
- Swagger: `http://localhost:8080/swagger`

### docker-compose.yml

- Includes:
  - API container
  - Reverse proxy using Nginx
  - Environment-specific config

---

## Testing

- Use Swagger UI or Postman to hit `/auth/token`, then use the token for secured endpoints.
- Supports v1 and v2 via Swagger dropdown or `Accept` header: `application/json;v=2.0`

---

## Documentation

- `openapi/openapi.yaml` — Complete OpenAPI 3.0 Spec.
- `README.md` — Architecture, usage, and deployment documentation.

---

