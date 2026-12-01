# Biblioteca.Notificaciones

**Notificaciones (notifications)** service: In-app notices for readers (reservation available, fine registered, loan due soon).

- Port: `5006` (Swagger at `http://localhost:5006/swagger` in Development)
- Database: `NotificacionesDB` (SQL Server, EF Core migrations in `Biblioteca.Notificaciones/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET | `/api/v1/Avisos/mios` | Authenticated | My notices (paged: `page`, `pageSize`) |
| GET | `/api/v1/Avisos/{id}` | Authenticated | Notice detail |
| PATCH | `/api/v1/Avisos/{id}/leido` | Authenticated | Mark as read |
| DELETE | `/api/v1/Avisos/{id}` | Authenticated | Delete a notice |
| POST | `/api/v1/internal/avisos` | `X-Service-Key` | Create a notice; used by Reservas and Multas |
| POST | `/api/v1/internal/avisos/generacion-vencimientos` | `X-Service-Key` | Generate due-soon notices from Prestamos; meant to be triggered by a scheduler |

## Notes

Pass the same `Jwt__*` and `Services__Key` values as the other APIs.

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\notificaciones\Biblioteca.Notificaciones
```

See the [root README](../../README.md) for the full local setup.
