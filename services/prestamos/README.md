# Biblioteca.Prestamos

**Prestamos (loans)** service: Loans and returns. Checks stock (Catalogo) and pending fines (Multas) before lending, and notifies Reservas on return.

- Port: `5003` (Swagger at `http://localhost:5003/swagger` in Development)
- Database: `PrestamosDB` (SQL Server, EF Core migrations in `Biblioteca.Prestamos/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/api/v1/Prestamos` | Lector | Request a 14-day loan (max 3 active, no overdue loans, no pending fines) |
| GET | `/api/v1/Prestamos` | Administrador | List loans |
| GET | `/api/v1/Prestamos/mis` | Lector | My loans |
| GET | `/api/v1/Prestamos/{id}` | Authenticated | Loan detail |
| POST | `/api/v1/Prestamos/{id}/devolucion` | Administrador | Register a return; restocks, activates the first pending reservation and creates a fine if late |
| GET | `/api/v1/internal/prestamos/por-vencer` | `X-Service-Key` | Loans about to expire; used by Notificaciones |

## Notes

Supporting services (Multas, Reservas) degrade gracefully: if they are down, the loan operation completes and the response includes a warning. A down Catalogo returns 503.

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\prestamos\Biblioteca.Prestamos
```

See the [root README](../../README.md) for the full local setup.
