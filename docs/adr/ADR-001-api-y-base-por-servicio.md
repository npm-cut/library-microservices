# ADR-001: Una API y una base de datos por servicio, con llamadas HTTP y tiempo máximo de 3 segundos

Estado: aceptada. Fecha: noviembre de 2026.

## Contexto

El sistema de biblioteca debe estar formado por APIs independientes que se integran entre sí. Cada API debe poder desarrollarse, probarse y desplegarse por separado. Algunos casos de uso cruzan varias APIs, por ejemplo, un préstamo consulta el stock en Catálogo y las multas pendientes en Multas.

## Decisión

- Seis APIs (Identidad, Catálogo, Préstamos, Reservas, Multas y Notificaciones), cada una con su propia base de datos y su propio contrato OpenAPI.
- Ninguna API lee la base de otra: toda integración pasa por HTTP, con endpoints internos (`/api/v1/internal/...`) para las operaciones que solo usan otras APIs.
- Cada llamada entre APIs usa un HttpClient tipado con tiempo máximo de 3 segundos.
- Degradación controlada: si falta una API **necesaria** (por ejemplo, Catálogo al crear un préstamo) se responde 503; si falta una API de **apoyo** (por ejemplo, Multas, Reservas o Notificaciones) la operación principal se completa y la respuesta incluye una advertencia.

## Alternativas consideradas

- **Una sola API con una base compartida**: más simple, pero no cumple la independencia buscada y mezcla responsabilidades de dominios distintos.
- **Mensajería asíncrona (cola de eventos)**: más resistente a caídas, pero agrega infraestructura y complejidad que no se justifican para el alcance del proyecto.

## Consecuencias

- Cada API puede desarrollarse y probarse de forma aislada, con clientes falsos en las pruebas unitarias.
- Se pierden las transacciones entre servicios: por ejemplo, si la devolución se registra pero Reservas no responde, la reserva no se activa y solo queda la advertencia en la respuesta.
- Hay que mantener los contratos al día y coordinar los cambios (ver `docs/contratos/CHANGELOG.md`).