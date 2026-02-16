# User Management API

ASP.NET Core Web API for managing users with full CRUD operations, input validation, and custom middleware. Built for **Course 5: Building AI-Powered APIs with Copilot** in the [Microsoft Full-Stack Developer Professional Certificate](https://www.coursera.org/professional-certificates/microsoft-full-stack-developer) on Coursera.

## Endpoints

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| `GET` | `/api/users` | No | List all users (supports `?role=`, `?search=`, `?page=`, `?pageSize=`) |
| `GET` | `/api/users/{id}` | No | Get user by ID |
| `POST` | `/api/users` | API Key | Create a new user |
| `PUT` | `/api/users/{id}` | API Key | Update an existing user |
| `DELETE` | `/api/users/{id}` | API Key | Soft-delete a user |

## Authentication

Mutating operations (POST, PUT, DELETE) require an API key header:

```
X-Api-Key: eventease-api-key-2026
```

GET requests are open for read-only access.

## Validation

All create/update requests are validated with DataAnnotations:
- `Name`: required, 2-100 characters
- `Email`: required, valid email format, unique across users
- `Role`: required, must be `Admin`, `User`, or `Manager`

Invalid requests return structured error responses with field-level messages.

## Middleware

Two custom middleware components in the pipeline:

1. **RequestLoggingMiddleware** - logs every request/response with HTTP method, path, status code, and elapsed time in milliseconds
2. **ApiKeyAuthMiddleware** - enforces API key authentication on write operations, returns 401 with JSON error for unauthorized requests

## Project Structure

```
UserManagementApi/
├── Controllers/
│   └── UsersController.cs         # CRUD endpoints with validation
├── Models/
│   ├── User.cs                    # user entity with DataAnnotations
│   ├── UserDto.cs                 # create/update DTO
│   └── ApiResponse.cs             # standardized response wrapper
├── Services/
│   └── UserService.cs             # in-memory CRUD + duplicate checks + pagination
├── Middleware/
│   ├── RequestLoggingMiddleware.cs # request/response logging
│   └── ApiKeyAuthMiddleware.cs    # API key authentication
├── Program.cs                     # service registration + middleware pipeline
└── appsettings.json               # config with API key
```

## How Copilot Assisted

1. **Writing API endpoints** - Copilot generated the initial controller scaffolding with proper `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]` attributes and suggested the `CreatedAtAction` return pattern for POST
2. **Enhancing with validation** - Copilot recommended DataAnnotations on the model (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[RegularExpression]`) and helped generate the ModelState error extraction pattern
3. **Debugging** - Copilot identified issues with duplicate email checking (case sensitivity), null reference handling on `GetById`, and the middleware pipeline ordering (logging before auth). it suggested `StringComparison.OrdinalIgnoreCase` for email comparison and the soft-delete pattern instead of hard delete
4. **Middleware implementation** - Copilot generated the `RequestLoggingMiddleware` with `Stopwatch` timing and the `ApiKeyAuthMiddleware` with the `RequestDelegate` pipeline pattern, suggesting the approach of skipping auth for GET requests
5. **Response standardization** - Copilot suggested the generic `ApiResponse<T>` wrapper with static factory methods (`Ok`, `Fail`) for consistent JSON output across all endpoints

## Build & Run

```bash
dotnet build    # 0 errors, 0 warnings
dotnet run      # launches at http://localhost:5111
```

## Example Requests

```bash
# list all users
curl http://localhost:5111/api/users

# search users
curl "http://localhost:5111/api/users?search=alice&role=Admin"

# create user (requires API key)
curl -X POST http://localhost:5111/api/users \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: eventease-api-key-2026" \
  -d '{"name":"Jane Doe","email":"jane@example.com","role":"User"}'

# update user
curl -X PUT http://localhost:5111/api/users/1 \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: eventease-api-key-2026" \
  -d '{"name":"Alice J.","email":"alice@example.com","role":"Manager"}'

# delete user
curl -X DELETE http://localhost:5111/api/users/1 \
  -H "X-Api-Key: eventease-api-key-2026"
```

## Author

Sunny Jayendra Patel
