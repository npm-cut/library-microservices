# Biblioteca.Catalogo

**Catalogo (catalog)** service: Books, authors, categories and stock.

- Port: `5002` (Swagger at `http://localhost:5002/swagger` in Development)
- Database: `CatalogoDB` (SQL Server, EF Core migrations in `Biblioteca.Catalogo/Migrations`)
- Stack: ASP.NET Core Web API (.NET 10), Entity Framework Core, JWT bearer authentication, URL versioning, Swagger

## Endpoints

| Method | Route | Access | Purpose |
|---|---|---|---|
| GET | `/api/v1/Libros`, `/api/v1/Autores`, `/api/v1/Categorias` (and `/{id}`) | Authenticated | Read the catalog |
| POST, PUT, DELETE | `/api/v1/Libros`, `/api/v1/Autores`, `/api/v1/Categorias` | Administrador | Manage the catalog (ISBN is unique) |
| POST | `/api/v1/internal/libros/{id}/stock/descuento` | `X-Service-Key` | Atomically decrement stock (409 if not enough); used by Prestamos |
| POST | `/api/v1/internal/libros/{id}/stock/reposicion` | `X-Service-Key` | Increment stock on return; used by Prestamos |

## Notes

Not implemented yet: text search and the Open Library ISBN lookup that appear in the OpenAPI contract.

## Configuration

Set through environment variables (never committed): `ConnectionStrings__MiConexion`, `Jwt__Key` (same value in all APIs, at least 32 characters), `Jwt__Issuer`, `Jwt__Audience` and `Services__Key`. The `Properties/launchSettings.json` profile sets the connection string and issuer/audience for local runs; `scripts/iniciar-apis.ps1` generates the keys.

## Run

```powershell
dotnet run --project services\catalogo\Biblioteca.Catalogo
```

See the [root README](../../README.md) for the full local setup.
