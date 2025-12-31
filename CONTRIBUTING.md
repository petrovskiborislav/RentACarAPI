# Contributing

## Architecture (DDD-lite, single project)

This repository follows a DDD-inspired (Clean Architecture lite) layout **inside a single web project**.

- `Domain/` – entity model (no ASP.NET dependencies)
- `Application/` – use-cases, contracts (DTOs), abstractions
- `Infrastructure/` – implementation details: EF Core, seeding, security implementations
- `API/` – HTTP layer (controllers, middleware, current-user)

### Rules of thumb

- Controllers should not query EF directly.
- Use-cases live in `Application`.
- Infrastructure contains implementations (EF, password hashing, seeding).
- Do not expose EF entities from controllers; use DTOs.

## Authorization

- JWT Bearer auth.
- Admin write endpoints use `[Authorize(Roles = "Admin")]`.

## Seeding (Development only)

- Seeding runs on startup when `ASPNETCORE_ENVIRONMENT=Development`.
- Seeds default roles: `Admin`, `Employee`, `Customer`.
- Seeds a default admin user using `SeedAdmin` configuration from `appsettings.Development.json`.
- Seeds demo locations/categories/cars.

## Error responses

- `ApiExceptionMiddleware` converts common exceptions into JSON `{ "message": "..." }`.
