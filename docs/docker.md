# Ejecucion con Docker Compose

Levanta SQL Server y las 6 APIs en contenedores. El cliente React se ejecuta aparte con `npm run dev` dentro de `client/` (usa los puertos 5001 a 5006 publicados por Docker).

## Requisitos

- Docker Desktop con Docker Compose v2.

## Pasos

1. Copia `.env.docker.example` como `.env` y reemplaza los tres valores (contrasena de SQL Server, clave JWT de al menos 32 caracteres y clave de servicio). El archivo `.env` no se sube a Git.
2. Levanta SQL Server y las APIs: `docker compose up -d --build`
3. Crea las 6 bases con sus migraciones (solo la primera vez): `docker compose run --rm migrar`
4. Inicia el cliente: `cd client`, `npm install`, `npm run dev`.

## Puertos

| Servicio | Puerto |
| --- | --- |
| Identidad | 5001 |
| Catalogo | 5002 |
| Prestamos | 5003 |
| Reservas | 5004 |
| Multas | 5005 |
| Notificaciones | 5006 |
| SQL Server | 1433 |

## Notas

- Las APIs no migran al arrancar: el paso 3 crea las bases `IdentidadDB`, `CatalogoDB`, `PrestamosDB`, `ReservasDB`, `MultasDB` y `NotificacionesDB`.
- Dentro de la red de Compose las APIs se llaman por nombre de servicio (por ejemplo `http://catalogo:5002`), definido con las variables `Services__*Url`.
- Para detener todo: `docker compose down` (agrega `-v` para borrar tambien los datos).
- Alternativa sin Docker: `scripts/crear-bases.ps1` y `scripts/iniciar-apis.ps1`.