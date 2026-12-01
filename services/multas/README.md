# Biblioteca.Multas

**Multas (fines)** service: Fines for late returns, payment, cancellation and fine configuration.

- Port: `5005` (Swagger at `http://localhost:5005/swagger` in Development)
- Database: `MultasDB` (SQL Server, EF Core migrations in `Biblioteca.Multas/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET, PUT | `/api/v1/configuracion-multa` | Administrador | Read or change whether money fines are enabled and the daily amount (disabled by default, 500 per day) |
| GET | `/api/v1/Multas` | Administrador | List fines |
| GET | `/api/v1/Multas/mis` | Lector | My fines |
| GET | `/api/v1/Multas/{id}` | Authenticated | Fine detail |
| POST | `/api/v1/Multas/{id}/pago` | Administrador | Register payment |
| POST | `/api/v1/Multas/{id}/anulacion` | Administrador | Cancel a fine with a reason |
| POST | `/api/v1/internal/multas` | `X-Service-Key` | Create a fine (one per loan); used by Prestamos |
| GET | `/api/v1/internal/multas/usuarios/{usuarioId}/pendientes` | `X-Service-Key` | Pending fines of a user; used by Prestamos |

## Notes

Creating a fine also asks Notificaciones to notify the reader.

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\multas\Biblioteca.Multas
```

See the [root README](../../README.md) for the full local setup.
