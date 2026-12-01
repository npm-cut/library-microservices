# Matriz de trazabilidad

Relaciona cada requerimiento (RF/RNF/HU) con el caso de uso que lo realiza, la API y el endpoint que lo implementa y la evidencia de que funciona. Versión 1.0, 21 de noviembre de 2026.

Los requerimientos y los endpoints salen de las descripciones de los contratos (`docs/contratos/*.openapi.yaml`). Los casos de uso (UC-xx) son los de `docs/diagramas/01-casos-de-uso.md`.

Evidencia: **E2E 1..6** son las secciones de la prueba de punta a punta (`tests/e2e/prueba-e2e.ps1`); **Unitarias** son las pruebas xUnit de `tests/`; **Cliente** es la pantalla del cliente React que lo usa.

## Requerimientos funcionales

| Requerimiento | Qué cubre | Caso de uso | API | Endpoint | Evidencia |
|---|---|---|---|---|---|
| RF-01 | Registro de usuarios; el rol Lector se asigna solo | UC-01 | Identidad | POST /api/v1/auth/register | E2E 1; Cliente: Login |
| RF-02 | Inicio de sesión | UC-02 | Identidad | POST /api/v1/auth/login | E2E 1; Cliente: Login |
| RF-03, RF-04 | El Administrador crea y gestiona usuarios con cualquier rol | UC-03 | Identidad | GET, POST, DELETE /api/v1/usuarios (la edición con PUT y la consulta por id solo están en el contrato) | Cliente: Admin Usuarios |
| RF-05 | Token con el rol y autorización por rol en todas las APIs | UC-02 | Identidad y las 5 restantes | POST /api/v1/auth/login; endpoints protegidos | E2E 1 (401 sin token) y E2E 2 (403 a un Lector) |
| RF-06, RF-10 | Alta, edición y baja de libros por el Administrador | UC-06 | Catálogo | POST, PUT, DELETE /api/v1/libros | E2E 2; Cliente: Admin Libros |
| RF-09 | Consulta de libros (listado y detalle; la búsqueda por texto aún no está implementada) | UC-04, UC-05 | Catálogo | GET /api/v1/libros | E2E 2; Cliente: Catálogo |
| RF-12 | Completar datos del libro por ISBN con una API externa (3 s de espera) | UC-09 | Catálogo | GET /api/v1/libros/isbn/{isbn}/datos-externos | No implementado (solo está en el contrato) |
| RF-13, RF-14, RF-18, RF-19 | Solicitar préstamo de 14 días; valida stock, máximo 3 activos, sin atraso y sin multas pendientes | UC-10, UC-11, UC-12 | Préstamos (consulta a Catálogo y Multas) | POST /api/v1/prestamos | E2E 3 y 6; Unitarias Préstamos; Cliente: Catálogo |
| RF-15, RF-17 | Registrar la devolución, reponer stock y activar la primera reserva pendiente | UC-14, UC-18 | Préstamos (llama a Catálogo, Multas y Reservas) | POST /api/v1/prestamos/{id}/devolucion | E2E 4 y 6; Cliente: Admin Préstamos |
| RF-16 | El Lector consulta sus préstamos | UC-13 | Préstamos | GET /api/v1/prestamos/mis | E2E 4; Cliente: Mis préstamos |
| RF-20, RF-23 | Reservar un libro sin stock; no permite reservas duplicadas | UC-16 | Reservas (consulta a Catálogo) | POST /api/v1/reservas | E2E 3; Cliente: Catálogo |
| RF-21, RF-22 | Activar la reserva al devolver el libro (48 horas para retirar) y expirarla | UC-18 | Reservas | POST /api/v1/internal/reservas/libro/{libroId}/disponible | E2E 4 |
| RF-24 | Registrar una multa por atraso, una por préstamo | UC-19 | Multas | POST /api/v1/internal/multas | E2E 6; Unitarias Multas |
| RF-25, RF-27 | El Administrador gestiona multas: pago, anulación y configuración | UC-21 | Multas | GET /api/v1/multas; POST /api/v1/multas/{id}/pago; POST /api/v1/multas/{id}/anulacion; GET, PUT /api/v1/configuracion-multa | E2E 6; Unitarias Multas; Cliente: Admin Multas |
| RF-26 | El Lector consulta sus multas | UC-20 | Multas | GET /api/v1/multas/mis | E2E 6; Cliente: Mis multas |
| RF-28 | Detectar préstamos por vencer y generar avisos | UC-24 | Notificaciones (consulta a Préstamos) | POST /api/v1/internal/avisos/generacion-vencimientos; GET /api/v1/internal/prestamos/por-vencer | Prueba manual |
| RF-29 | Bandeja de avisos del usuario | UC-23 | Notificaciones | GET /api/v1/avisos/mios | E2E 4; Cliente: Avisos |
| RF-30 | Generar avisos de reserva disponible y de multa registrada | UC-22 | Notificaciones | POST /api/v1/internal/avisos | E2E 4 y 6 |
| RF-31 | Marcar un aviso como leído y eliminarlo | UC-23 | Notificaciones | PATCH /api/v1/avisos/{id}/leido; DELETE /api/v1/avisos/{id} | E2E 4; Cliente: Avisos |

## Funcionalidades sin RF citado en los contratos

| Qué cubre | Caso de uso | API | Endpoint | Evidencia |
|---|---|---|---|---|
| Consulta de todos los préstamos (Administrador) | UC-15 | Préstamos | GET /api/v1/prestamos | Cliente: Admin Préstamos |
| Consulta y cancelación de reservas; registro del retiro | UC-17 | Reservas | GET /api/v1/reservas/mis; GET /api/v1/reservas; DELETE /api/v1/reservas/{id}; POST /api/v1/reservas/{id}/retiro | E2E 5; Cliente: Mis reservas y Admin Reservas |
| Gestión de autores y categorías | UC-07, UC-08 | Catálogo | /api/v1/autores y /api/v1/categorias | E2E 2; Cliente: Admin Libros |

## Requerimientos no funcionales

| Requerimiento | Qué cubre | Cómo se cumple | Evidencia |
|---|---|---|---|
| RNF-05 | Tiempo de espera de 3 segundos entre APIs; si una API de apoyo no responde, la operación devuelve 503 o continúa con una advertencia | HttpClient tipado con timeout de 3 s en cada cliente; ver ADR-001 | Unitarias con clientes falsos (Préstamos, Multas) |
| Seguridad de secretos | Ninguna clave en el código ni en Git | Variables de entorno; ver ADR-002 y .env.example | Revisión del repositorio |

## Pantallas del cliente y APIs que usan

| Pantalla | Rol | APIs |
|---|---|---|
| Login y registro | Todos | Identidad |
| Catálogo (pedir préstamo, reservar) | Lector | Catálogo, Préstamos, Reservas |
| Mis préstamos / Mis reservas / Mis multas | Lector | Préstamos, Reservas, Multas (y Catálogo para los títulos) |
| Avisos | Todos | Notificaciones |
| Libros | Administrador | Catálogo |
| Préstamos, Reservas, Multas | Administrador | Préstamos, Reservas, Multas |
| Usuarios | Administrador | Identidad |

## Historias de usuario

Cada historia del backlog (tablero del proyecto) con los requerimientos que cubre y dónde se implementa.

| Historia | Requerimientos | API o pantalla |
|---|---|---|
| HU-01 Registro de usuarios | RF-01 | Identidad |
| HU-02 Inicio de sesión con token JWT | RF-02, RF-05 | Identidad |
| HU-03 El Administrador crea usuarios con rol | RF-03, RF-04 | Identidad; Cliente: Admin Usuarios |
| HU-04 El Administrador gestiona libros | RF-06, RF-10, RF-11 | Catálogo; Cliente: Admin Libros |
| HU-05 Búsqueda de libros | RF-09 | Catálogo; Cliente: Catálogo |
| HU-06 El Administrador gestiona autores y categorías | RF-07, RF-08 | Catálogo; Cliente: Admin Libros |
| HU-07 El Lector solicita un préstamo | RF-13, RF-14, RF-18, RF-19 | Préstamos; Cliente: Catálogo |
| HU-08 El Administrador registra la devolución | RF-15, RF-17 | Préstamos; Cliente: Admin Préstamos |
| HU-09 El Lector consulta sus préstamos | RF-16 | Préstamos; Cliente: Mis préstamos |
| HU-10 El Lector reserva un libro sin stock | RF-20, RF-23 | Reservas; Cliente: Catálogo y Mis reservas |
| HU-11 La reserva pasa a Disponible al devolver el libro | RF-21, RF-22 | Reservas; Cliente: Admin Reservas |
| HU-12 Una devolución con atraso genera una multa | RF-24, RF-27 | Multas |
| HU-13 El Administrador registra el pago o anula una multa | RF-25 | Multas; Cliente: Admin Multas |
| HU-14 El Lector consulta sus multas | RF-26 | Multas; Cliente: Mis multas |
| HU-15 Aviso antes del vencimiento de un préstamo | RF-28 | Notificaciones |
| HU-16 Bandeja de avisos del usuario | RF-29, RF-30, RF-31 | Notificaciones; Cliente: Avisos |
| HU-17 Manejo de sesión expirada y errores en el cliente | RF-32, RF-35 | Cliente (sesión, errores y estados de carga) |

Tareas técnicas que cubren requerimientos: T-12 contratos OpenAPI (RNF-09), T-13 plantilla común de servicio (RNF-08, RNF-10), T-15 cliente HTTP con tiempo de espera (RNF-05), T-17 docker compose (RNF-08), T-18 vistas del Lector (RF-33) y T-19 vistas del Administrador (RF-34).

## Requerimientos que completan la matriz

| Requerimiento | Qué cubre | Caso de uso | API | Endpoint | Evidencia |
|---|---|---|---|---|---|
| RF-07 | Gestión de autores | UC-07 | Catálogo | GET, POST, PUT, DELETE /api/v1/autores | E2E 2; Cliente: Admin Libros |
| RF-08 | Gestión de categorías | UC-08 | Catálogo | GET, POST, PUT, DELETE /api/v1/categorias | E2E 2; Cliente: Admin Libros |
| RF-11 | Stock de los libros (alta con ejemplares y descuento o reposición interna) | UC-06 | Catálogo | POST /api/v1/libros; POST /api/v1/internal/libros/{id}/stock/descuento y /reposicion | E2E 2 y 3 |
| RF-32 | Cliente que consume las APIs con sesión y manejo de la sesión expirada | | Cliente | Proxy de Vite hacia las 6 APIs; ver ADR-003 | Prueba manual del cliente |
| RF-33 | Vistas del Lector | | Cliente | Catálogo, Mis préstamos, Mis reservas, Mis multas y Avisos | Prueba manual del cliente |
| RF-34 | Vistas del Administrador | | Cliente | Libros, Préstamos, Reservas, Multas y Usuarios | Prueba manual del cliente |
| RF-35 | Estados de carga y mensajes de error legibles | | Cliente | Todas las pantallas | Prueba manual del cliente |

## Nota

La numeración de RF, RNF y HU corresponde a la especificación de requerimientos del proyecto, que no se incluye en este repositorio.
