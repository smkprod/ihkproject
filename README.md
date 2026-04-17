# Expense Claims MVP

Web-based MVP for the IHK Abschlussprojekt:

**Entwicklung einer webbasierten Anwendung zur digitalen Auslagenerstattung**

The application digitizes the internal expense reimbursement process for Remira Supply Chain GmbH. Employees can create reimbursement requests, upload receipts, and track status changes. Reviewer, Accounting, and Administrator roles process the workflow through a structured web interface.

## Tech Stack

### Backend
- ASP.NET Core Web API
- C# / .NET 9
- Entity Framework Core
- ASP.NET Core Identity
- JWT authentication
- SQLite

### Frontend
- React
- TypeScript
- Vite
- React Router
- Fetch API

## Architecture

```text
src/
  ExpenseClaims.Api
  ExpenseClaims.Application
  ExpenseClaims.Domain
  ExpenseClaims.Infrastructure
frontend/
```

### Layer responsibilities
- `ExpenseClaims.Domain`: entities, enums, domain rules
- `ExpenseClaims.Application`: DTOs, interfaces, services, use cases
- `ExpenseClaims.Infrastructure`: EF Core, Identity, JWT, local file storage, seeding
- `ExpenseClaims.Api`: controllers, middleware, Swagger, DI, HTTP pipeline
- `frontend`: role-aware React SPA

## Implemented Features

- JWT login
- role-based authorization
- demo seed users for all required roles
- expense request creation and draft editing
- submit, approve, reject, mark-paid workflow
- receipt upload with file type and size validation
- receipt download endpoint
- admin user management
- dashboard overview endpoint
- payout summary report endpoint
- Swagger API documentation
- responsive React frontend with role-aware navigation

## Roles

- `Employee`
- `Reviewer`
- `Accounting`
- `Administrator`

## Workflow Statuses

- `Draft`
- `Submitted`
- `WaitingForReview`
- `Approved`
- `Rejected`
- `Paid`

Note: the MVP actively uses `Draft`, `WaitingForReview`, `Approved`, `Rejected`, and `Paid`. `Submitted` remains available in the enum for future workflow refinement.

## Demo Accounts

- `admin@remira.local` / `Admin123!`
- `employee@remira.local` / `Employee123!`
- `reviewer@remira.local` / `Reviewer123!`
- `accounting@remira.local` / `Accounting123!`

## Seeded Demo Data

The application creates demo expense requests in different statuses:
- draft
- waiting for review
- approved
- rejected
- paid

## API Endpoints

### Auth
- `POST /api/auth/login`

### Dashboard
- `GET /api/dashboard/overview`

### Expense Requests
- `GET /api/expenserequests`
- `GET /api/expenserequests/{id}`
- `POST /api/expenserequests`
- `PUT /api/expenserequests/{id}`
- `POST /api/expenserequests/{id}/submit`
- `POST /api/expenserequests/{id}/approve`
- `POST /api/expenserequests/{id}/reject`
- `POST /api/expenserequests/{id}/mark-paid`
- `POST /api/expenserequests/{id}/receipt`

### Receipts
- `GET /api/receipts/{id}/download`

### Users
- `GET /api/users`
- `POST /api/users`
- `PUT /api/users/{id}/roles`

### Reports
- `GET /api/reports/payout-summary?from=...&to=...`

## Local Setup

### Prerequisites
- .NET SDK `9.0.307`
- Node.js 18+ and npm

### Backend
```powershell
cd D:\le-Project\auslaggemanagment

dotnet run --project .\src\ExpenseClaims.Api\
```

The backend starts on:
- `http://localhost:5187`
- `https://localhost:7027`

Swagger:
- `http://localhost:5187/swagger`

Database:
- SQLite file `expenseclaims.db` is created automatically on first start.

Receipt storage:
- uploaded files are stored in `storage/receipts`

### Frontend
```powershell
cd D:\le-Project\auslaggemanagment\frontend
npm install
npm run dev
```

Frontend dev server:
- `http://localhost:5173`

### Production build checks
```powershell
cd D:\le-Project\auslaggemanagment
 dotnet build .\src\ExpenseClaims.Api\ExpenseClaims.Api.csproj

cd .\frontend
npm run build
```

## Notes

- This project is intentionally scoped as an IHK MVP and avoids unnecessary enterprise complexity.
- Receipt files are stored locally for the MVP.
- No email notifications, Teams integration, banking integration, or tax calculation are included.
- Authentication is JWT-based and intended for internal usage in a demo/MVP environment.