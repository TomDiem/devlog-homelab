# DevLog API

A personal Architecture Decision Record (ADR) API. Tracks technical decisions across projects with full state history.

## Why this exists

Working across multiple projects simultaneously, context behind technical choices (why Supabase over Firebase, why PostGIS, why Token Bucket rate limiting) gets lost. This API solves that.

## Stack

- **.NET 10** Minimal APIs
- **Clean Architecture** — Domain → Application → Infrastructure → API
- **MediatR** (CQRS)
- **FluentValidation** with pipeline behavior
- **EF Core + SQLite** — zero infra, clone and run
- **Result pattern** — no exceptions for control flow
- **xUnit + NSubstitute + FluentAssertions**

## Architecture

```
src/
├── DevLog.Domain/          # Entities, enums, interfaces — no dependencies
├── DevLog.Application/     # Handlers, validators, DTOs — depends on Domain
├── DevLog.Infrastructure/  # EF Core, repos — depends on Application
└── DevLog.Api/             # Endpoints, middleware, DI — composes everything

tests/
├── DevLog.UnitTests/       # Domain logic + handler tests (NSubstitute mocks)
└── DevLog.IntegrationTests/# End-to-end with WebApplicationFactory + SQLite in-memory
```

## Decision state machine

```
Proposed → Accepted → Deprecated
                    → Superseded
```

Terminal states: `Deprecated`, `Superseded`. Invalid transitions return a `Result.Failure` (no exceptions).

## Running

```bash
dotnet run --project src/DevLog.Api
# → http://localhost:5000/swagger
```

## Testing

```bash
dotnet test
```

## Endpoints

| Method | Path | Description |
|--------|------|-------------|
| `POST` | `/api/decisions` | Create a decision |
| `GET` | `/api/decisions` | List — filter by `status`, `tag`, `project` |
| `GET` | `/api/decisions/{id}` | Get by id |
| `PATCH` | `/api/decisions/{id}/status` | Transition status |
| `GET` | `/api/decisions/{id}/timeline` | Full status history |

## Example

```bash
# Create
curl -X POST http://localhost:5000/api/decisions \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Use SQLite for local dev",
    "context": "Need a database that requires zero setup",
    "rationale": "SQLite is embedded, EF Core supports it, clone-and-run experience",
    "project": "DevLog",
    "tags": ["database", "infra"]
  }'

# Accept it
curl -X PATCH http://localhost:5000/api/decisions/{id}/status \
  -H "Content-Type: application/json" \
  -d '{"newStatus": 1, "reason": "approved by team"}'

# Filter
curl "http://localhost:5000/api/decisions?status=Accepted&project=DevLog"
```
