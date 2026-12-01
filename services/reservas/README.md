# Biblioteca.Reservas

**Reservas (reservations)** service: Reservations for books without stock and their activation when a copy is returned.

- Port: `5004` (Swagger at `http://localhost:5004/swagger` in Development)
- Database: `ReservasDB` (SQL Server, EF Core migrations in `Biblioteca.Reservas/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/api/v1/Reservas` | Lector | Reserve a book without stock (no duplicates) |
| GET | `/api/v1/Reservas` | Administrador | List reservations |
| GET | `/api/v1/Reservas/mis` | Lector | My reservations |
| GET | `/api/v1/Reservas/{id}` | Authenticated | Reservation detail |
| DELETE | `/api/v1/Reservas/{id}` | Authenticated | Cancel a reservation |
| POST | `/api/v1/Reservas/{id}/retiro` | Administrador | Register the pickup |
| POST | `/api/v1/internal/reservas/libro/{libroId}/disponible` | `X-Service-Key` | Activate the first pending reservation (48 hours to pick up); used by Prestamos |

## Notes

On activation it asks Notificaciones to create a notice for the reader.

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\reservas\Biblioteca.Reservas
```

See the [root README](../../README.md) for the full local setup.
