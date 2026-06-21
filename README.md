# Event Management System

A full-stack event management application for creating events and managing attendee registrations. Built as a take-home exercise with ASP.NET Core 8, React + Vite, and xUnit.

## Features

- **Events CRUD**: Create, list, view, and update events (title, description, date, max capacity)
- **Registration management**: Register/unregister users and view attendees
- **Business rules enforced**:
  - Cannot register for past events
  - Cannot exceed event capacity
  - Cannot register the same user twice for the same event
  - Cannot reduce max capacity below current registration count
- **In-memory storage**: Data resets when the API restarts
- **Responsive frontend**: Event listing, create/edit forms, and event details with registration UI

## Tech Stack

| Layer    | Technology              |
|----------|-------------------------|
| Backend  | ASP.NET Core 8 Web API  |
| Frontend | React 19 + Vite + TypeScript |
| Testing  | xUnit                   |
| Storage  | In-memory collections   |

## Project Structure

```
EventManagement/
├── backend/
│   ├── EventManagement.Api/          # Web API
│   │   ├── Controllers/              # HTTP endpoints
│   │   ├── DTOs/                     # Request/response models with validation
│   │   ├── Exceptions/               # Domain-specific exceptions
│   │   ├── Models/                   # Domain entities
│   │   ├── Services/                 # Business logic
│   │   └── Storage/                  # In-memory data store
│   └── EventManagement.Tests/        # Unit tests for business logic
├── frontend/                         # React SPA
│   └── src/
│       ├── components/               # Shared UI components
│       ├── pages/                    # Route pages
│       ├── services/                 # API client layer
│       ├── types/                    # TypeScript interfaces
│       └── utils/                    # Helpers
├── EventManagement.sln
└── README.md
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) (Node 20+ recommended)

## Getting Started

### 1. Run the Backend

```bash
cd backend/EventManagement.Api
dotnet restore
dotnet run
```

The API starts at **http://localhost:5000**.

Swagger UI is available in Development at **http://localhost:5000/swagger**.

### 2. Run the Frontend

In a separate terminal:

```bash
cd frontend
npm install
cp .env.example .env    # On Windows: copy .env.example .env
npm run dev
```

The frontend starts at **http://localhost:5173**.

### 3. Run Tests

From the repository root:

```bash
dotnet test
```

## API Endpoints

Base URL: `http://localhost:5000/api`

### Events

| Method | Endpoint           | Description        | Status Codes        |
|--------|--------------------|--------------------|---------------------|
| POST   | `/events`          | Create event       | 201, 400            |
| GET    | `/events`          | Get all events     | 200                 |
| GET    | `/events/{id}`     | Get event by ID    | 200, 404            |
| PUT    | `/events/{id}`     | Update event       | 200, 400, 404       |

### Registrations

| Method | Endpoint                                      | Description           | Status Codes   |
|--------|-----------------------------------------------|-----------------------|----------------|
| POST   | `/events/{eventId}/registrations`             | Register user         | 201, 400, 404  |
| DELETE | `/events/{eventId}/registrations/{userEmail}` | Unregister user       | 204, 404       |
| GET    | `/events/{eventId}/registrations`             | Get event attendees   | 200, 404       |

### Request Examples

**Create Event**

```json
POST /api/events
{
  "title": "Tech Meetup",
  "description": "Monthly developer meetup",
  "date": "2026-07-15T18:00:00Z",
  "maxCapacity": 50
}
```

**Register User**

```json
POST /api/events/{eventId}/registrations
{
  "userEmail": "attendee@example.com"
}
```

### Error Response Format

Validation and business rule errors return a consistent JSON shape:

```json
{
  "message": "Cannot register for past events."
}
```

Validation errors from model binding include field-level details:

```json
{
  "errors": {
    "Title": ["The Title field is required."]
  }
}
```

## Frontend Pages

| Route                 | Description                              |
|-----------------------|------------------------------------------|
| `/`                   | Event listing with capacity and status   |
| `/events/new`         | Create a new event                       |
| `/events/:id`         | Event details, attendees, registration   |
| `/events/:id/edit`    | Edit an existing event                   |

## Architecture Notes

- **Controllers** handle HTTP concerns and map exceptions to status codes
- **Services** contain all business logic and enforce rules
- **DTOs** use DataAnnotations for input validation
- **InMemoryStore** is registered as a singleton; services are scoped per request
- **TimeProvider** is injected for testable date/time comparisons
- No repository pattern, CQRS, MediatR, or AutoMapper — kept intentionally simple

## Business Rules (Test Coverage)

Unit tests in `EventManagement.Tests` cover:

- Event creation, retrieval, and updates
- Preventing capacity reduction below current registrations
- Past event registration blocking
- Capacity enforcement
- Duplicate registration prevention
- Unregistration and attendee listing

## Environment Variables

| Variable        | Default                      | Description      |
|-----------------|------------------------------|------------------|
| `VITE_API_URL`  | `http://localhost:5000/api`  | Backend API base |

## Development Notes

- CORS is configured for `http://localhost:5173` and `http://127.0.0.1:5173`
- Email addresses are normalized (trimmed, lowercased) before storage
- Event dates are compared against UTC time for past-event checks
- Data is not persisted; restarting the API clears all events and registrations

## License

This project was created as a technical exercise submission.
