# Contratos OpenAPI de las seis APIs

Cada API tiene su contrato en OpenAPI 3.0.3, escrito antes de implementarla (diseño primero). La implementación debe respetarlo y, si algo cambia, el cambio se registra en `CHANGELOG.md`.

| API | Archivo | Puerto local | Base de datos |
|---|---|---|---|
| Identidad | `identidad.openapi.yaml` | 5001 | IdentidadDB |
| Catálogo | `catalogo.openapi.yaml` | 5002 | CatalogoDB |
| Préstamos | `prestamos.openapi.yaml` | 5003 | PrestamosDB |
| Reservas | `reservas.openapi.yaml` | 5004 | ReservasDB |
| Multas | `multas.openapi.yaml` | 5005 | MultasDB |
| Notificaciones | `notificaciones.openapi.yaml` | 5006 | NotificacionesDB |

> Estado: el contrato de Catálogo incluye la búsqueda de libros y la consulta por ISBN a Open Library (`/libros/isbn/{isbn}/datos-externos`), que todavía no están implementadas en la API. En Identidad faltan también la consulta de un usuario por id y su edición (`PUT /usuarios/{id}`, que usa un campo `activo` aún no modelado). El resto de las operaciones de los seis contratos sí está implementado.

## Reglas comunes

- Versión en la URL: todas las rutas empiezan con `/api/v1`.
- Seguridad: JWT (`bearerAuth`) para el cliente, con los roles Administrador y Lector; las rutas `/api/v1/internal/...` usan la cabecera `X-Service-Key` (`serviceKey`) y no las llama el cliente web.
- Errores: siempre `application/problem+json` (esquema `ProblemDetails`), con los códigos 400, 401, 403, 404, 409, 500 y 503.
- Listados: parámetros `page` y `pageSize`, y cabecera `X-Total-Count` con el total.
- Tiempo de espera entre APIs: 3 segundos (RNF-05). Si una API de apoyo no responde, la operación devuelve 503 o continúa con una advertencia, según se indica en cada operación.
- Secretos: `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`, `Services__Key` y las cadenas de conexión van solo en variables de entorno o en un `.env` fuera de Git.

## Llamadas entre APIs

| Origen | Destino | Operación | Cuándo |
|---|---|---|---|
| Préstamos | Catálogo | `POST /internal/libros/{id}/stock/descuento` | Al crear un préstamo |
| Préstamos | Catálogo | `POST /internal/libros/{id}/stock/reposicion` | Al devolver |
| Préstamos | Multas | `GET /internal/multas/usuarios/{usuarioId}/pendientes` | Antes de crear un préstamo |
| Préstamos | Multas | `POST /internal/multas` | Al devolver con atraso |
| Préstamos | Reservas | `POST /internal/reservas/libro/{libroId}/disponible` | Al devolver |
| Reservas | Catálogo | `GET /libros/{id}` (con el token del Lector) | Al crear una reserva |
| Reservas | Notificaciones | `POST /internal/avisos` | Cuando una reserva queda Disponible |
| Multas | Notificaciones | `POST /internal/avisos` | Cuando se registra una multa |
| Notificaciones | Préstamos | `GET /internal/prestamos/por-vencer` | Al generar avisos de vencimiento |
| Catálogo | Open Library (externa) | Consulta por ISBN | Cuando el Administrador pide completar datos |

## Cómo verlos

Pega cualquier archivo en <https://editor.swagger.io> para revisarlo, o impórtalo en Postman (Import, OpenAPI) para generar la colección de pruebas.
