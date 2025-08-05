# Developer Onboarding Portal API - .NET Core Boilerplate

This project is a production-ready, API-first .NET Core boilerplate designed to simplify and standardize backend development. It enforces OpenAPI spec compliance, JWT-based authentication, API versioning, observability with Serilog, custom error middleware, and Docker-based deployment all following clean and modular architecture principles.

---

##  Requirements and Coverage

| Feature                         | Description |
|---------------------------------|-------------|
| API Contract                    | OpenAPI 3.0 spec defined with path parameters, query strings, and proper response codes 
|                                    for all endpoints. |
| Authentication                  | Secure JWT bearer token authentication. Role-based access implemented. |
| Versioning                      | Supported via URL and request headers (v1 and v2 available). |
| Logging                         | Console + file-based structured logging using Serilog. Correlation ID passed across requests. |
| Error Handling                  | Custom middleware to handle exceptions and return standardized error responses. |
| Swagger UI                      | Interactive UI with version grouping and prefilled bearer token support. |
| Extensibility                   | Clean modular architecture for adding new features, endpoints, and auth strategies. |
| Documentation                   | Includes setup guide, architecture summary, usage guide, and OpenAPI definitions. |
| Deployment                      | Dockerfile and docker-compose with basic nginx proxy support. |

---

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

## Middleware Implemented

- `ErrorHandlingMiddleware` - Captures unhandled exceptions and returns standardized JSON error responses.
- `RequestLoggingMiddleware` - Logs request data with correlation ID.
- Uses `app.UseMiddleware<>()` in `Program.cs` for pipeline inclusion.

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

---

##  Logging Setup

- Logging via **Serilog** to console and file.
- Correlation ID is generated per request using `X-Correlation-ID` header or created if missing.
- Output Format: `[Timestamp] [Level] [CorrelationId] Message`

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

- API: `http://localhost:8080`
- Swagger: `http://localhost:8080/swagger`

---

## Testing

- Use Swagger UI or Postman to hit `/auth/token`, then use the token for secured endpoints.
- Supports v1 and v2 via Swagger dropdown or `Accept` header: `application/json;v=2.0`

---

## Documentation

- `openapi/openapi.yaml` — Complete OpenAPI 3.0 Spec.
- `README.md` — Architecture, usage, and deployment documentation.

---

