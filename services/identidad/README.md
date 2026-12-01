# Biblioteca.Identidad

**Identidad (identity)** service: Registration, login and user administration. Issues the JWT that every other API validates.

- Port: `5001` (Swagger at `http://localhost:5001/swagger` in Development)
- Database: `IdentidadDB` (SQL Server, EF Core migrations in `Biblioteca.Identidad/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/api/v1/Auth/register` | Public | Register a reader (new users always get the `Lector` role) |
| POST | `/api/v1/Auth/login` | Public | Log in; returns a 2-hour Bearer token and the role |
| GET | `/api/v1/Usuarios` | Administrador | List users with their role |
| POST | `/api/v1/Usuarios` | Administrador | Create a user with a given role |
| DELETE | `/api/v1/Usuarios/{id}` | Administrador | Delete a user (not yourself, not the last administrator) |

## Notes

Roles are inserted by the `SeedRoles` migration (`Administrador` = Id 1, `Lector` = Id 2). The first administrator is created by promoting a registered user in the database (see the root README).

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\identidad\Biblioteca.Identidad
```

See the [root README](../../README.md) for the full local setup.
