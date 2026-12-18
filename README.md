# Employee Digital Wallet

A backend application built with **ASP.NET Core Web API (.NET 8)**. Currently, the project focuses on authentication and role-based authorization.

## Tech Stack

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQLite (local development database)
- JWT Bearer Authentication
- Swagger / OpenAPI

## Project Structure

```text
EmployeeWallet/
├── Backend/
│   ├── EmployeeWallet.Api/
│   ├── EmployeeWallet.Core/
│   ├── EmployeeWallet.Infrastructure/
│   └── EmployeeWallet.sln
├── Frontend/
└── README.md
```

## Implemented Features

### Authentication
- Login using email and password.
- Password hashing using PBKDF2-SHA256 with random salts.
- JWT access token generation.
- JWT token validation.
- Configurable token expiration.

### Authorization
- Two user roles: Admin and Employee.
- Role-based endpoint protection using `[Authorize]`.
- Protected endpoint to retrieve the currently authenticated user.
- Separate Admin and Employee authorization test endpoints.

### Database
- Entity Framework Core Code First setup.
- SQLite database for local development.
- User entity and database configuration.
- Unique email constraint.
- Initial database migration setup.

### Swagger
- API documentation using Swagger UI.
- JWT Bearer authentication support.
- Ability to authorize and test protected endpoints.

## Development Test Accounts

| Role | Email | Password |
|---|---|---|
| Admin | john.doe@wallet.com | Admin@123 |
| Employee | jane.smith@wallet.com | Employee@123 |

These accounts are intended for local development and testing only.

## Running the Backend

Navigate to the Backend directory:

```bash
cd Backend
```

Restore dependencies:

```bash
dotnet restore
```

Apply database migrations:

```bash
dotnet ef database update --project EmployeeWallet.Infrastructure --startup-project EmployeeWallet.Api
```

Run the API:

```bash
dotnet run --project EmployeeWallet.Api
```

Open Swagger using the HTTPS URL displayed in the terminal, followed by `/swagger`.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/login` | Authenticate and receive JWT |
| GET | `/api/auth/me` | Get current authenticated user |
| GET | `/api/auth/admin-check` | Admin-only authorization test |
| GET | `/api/auth/employee-check` | Employee-only authorization test |

## Current Progress

- [x] Solution and project structure
- [x] User entity and role definitions
- [x] EF Core database configuration
- [x] Password hashing
- [x] Login service
- [x] JWT generation and validation
- [x] Role-based authorization
- [x] Swagger JWT configuration
- [x] Development test users

## Pending Implementation

- [ ] Wallet creation and balance management
- [ ] Admin wallet credit
- [ ] Employee-to-employee transfers
- [ ] Daily transfer limit
- [ ] Transaction history and pagination
- [ ] Concurrency and idempotency handling
- [ ] Wallet freeze functionality
- [ ] Angular frontend
- [ ] Integration and concurrency tests

**Note:** This is an in-progress implementation. SQLite is currently used for local development; the database provider can be changed to PostgreSQL for the final implementation.
