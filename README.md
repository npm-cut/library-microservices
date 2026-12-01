# Library Microservices

[![CI](https://github.com/npm-cut/library-microservices/actions/workflows/ci.yml/badge.svg)](https://github.com/npm-cut/library-microservices/actions/workflows/ci.yml)

A library management system built as **six independent ASP.NET Core APIs** (.NET 10), each with its own SQL Server database, plus a **React web client**. It covers user accounts and roles, a book catalog with stock, loans and returns, reservations for out-of-stock books, late-return fines and user notifications.

The domain language (entities, routes, UI) is Spanish, because the system was designed for a Spanish-speaking library; this README and the code structure are documented in English.

## Architecture

| Service | Port | Database | Responsibility |
|---|---|---|---|
| Identidad (identity) | 5001 | IdentidadDB | Registration, login (JWT), users and roles |
| Catalogo (catalog) | 5002 | CatalogoDB | Books, authors, categories and stock |
| Prestamos (loans) | 5003 | PrestamosDB | Loans, returns, suspension for overdue loans |
| Reservas (reservations) | 5004 | ReservasDB | Reservations for books without stock |
| Multas (fines) | 5005 | MultasDB | Late fines, payment and fine configuration |
| Notificaciones (notifications) | 5006 | NotificacionesDB | In-app notices (due soon, fine, reservation available) |

- **One API and one database per service.** No service reads another service's database; integration is over HTTP.
- **Shared JWT.** Identidad issues the token; all APIs validate it. Roles: `Lector` (reader) and `Administrador`.
- **Service-to-service calls** use typed `HttpClient`s with a 3-second timeout and the `X-Service-Key` header on `/api/v1/internal/...` endpoints. If a *required* service is down the API answers 503; if a *supporting* one is down the main operation completes and the response carries a warning.
- **Layered code** in every API: controllers, repositories behind interfaces (dependency injection), DTOs with validation, exception-handling and request-logging middleware, URL versioning (`/api/v1`), Swagger with XML comments, EF Core migrations, BCrypt password hashing.
- **Client** (React 19 + Vite) reaches the APIs through a Vite dev proxy (`/svc/<api>`), so no CORS is needed.

Design documents (OpenAPI contracts, class/ER/sequence/state diagrams, ADRs, traceability matrix) are in [`docs/`](docs/README.md) and are written in Spanish.

## Business rules

- 14-day loans, at most 3 active loans per reader.
- An overdue loan suspends the reader until it is returned; pending fines also block new loans.
- Reservations go from *Pendiente* to *Disponible* (48 hours to pick up) and end as *Retirada*, *Cancelada* or *Expirada*.
- Money fines are off by default; an administrator can enable them and set the daily amount.

## Getting started (local, Windows)

Requirements: .NET SDK 10, SQL Server (Express is fine), Node.js 20+, PowerShell, and `dotnet-ef` (`dotnet tool install --global dotnet-ef`).

```powershell
# 1. Create the six databases (applies each service's migrations)
powershell -ExecutionPolicy Bypass -File scripts\crear-bases.ps1 -Servidor ".\SQLEXPRESS"

# 2. Start the six APIs (opens six windows; keys are generated randomly per run)
powershell -ExecutionPolicy Bypass -File scripts\iniciar-apis.ps1 -Servidor ".\SQLEXPRESS"

# 3. Start the client
cd client
npm ci
npm run dev        # http://localhost:5173
```

Each API exposes Swagger at `http://localhost:<port>/swagger`.

**First administrator.** Register a user in the client (new users are readers), then promote it in the Identidad database (role `Administrador` has Id 1):

```powershell
sqlcmd -S ".\SQLEXPRESS" -E -C -d IdentidadDB -Q "UPDATE Usuarios SET RolId = 1 WHERE Email = 'you@example.com'"
```

Sign out and in again to see the admin menu. Optional sample books: `scripts/seed-catalog.sql`.

**Docker.** `docker compose` can run SQL Server and the six APIs; see [`docs/docker.md`](docs/docker.md) (in Spanish). You can also open `Biblioteca.slnx` in a recent Visual Studio and use the "Todas las APIs" launch profile.

## Configuration

Secrets are never stored in the repository. Variable names are listed in [`.env.example`](.env.example) (`ConnectionStrings__MiConexion`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, `Services__Key`).

## Tests

```powershell
dotnet test tests\Prestamos.Tests
dotnet test tests\Multas.Tests
powershell -ExecutionPolicy Bypass -File tests\e2e\prueba-e2e.ps1 -Servidor ".\SQLEXPRESS"   # end to end, needs the six APIs running
```

xUnit tests use fake repositories and HTTP clients for the loan and fine rules. The end-to-end script drives the whole flow across the six APIs (register, login, lend, reserve, return, notify, overdue, fine, pay).

## Project structure

```
client/      React web client (Vite)
services/    The six APIs, one folder each (Biblioteca.<Service> project, with its own README)
docs/        OpenAPI contracts, diagrams, ADRs, traceability matrix (Spanish)
tests/       Unit tests (xUnit) and the end-to-end script
scripts/     Database creation, local startup, sample data
```

## Known limitations

- The catalog contract includes text search and an ISBN lookup against Open Library (`/libros/isbn/{isbn}/datos-externos`); neither is implemented yet.
- Identity exposes user listing, creation and deletion; user edit, lookup by id and an `activo` flag are in the contract but not implemented.
- Deleting a user does not clean up loans, reservations or fines owned by that user in other services.
- Services trust a single shared service key; there is no HTTPS or secret rotation in the local setup.
- The client keeps the session token in `sessionStorage` (see ADR-003); production would need a reverse proxy that reproduces the `/svc/<api>` routes.
- No CI pipeline yet.

## License

MIT, see [LICENSE](LICENSE).
