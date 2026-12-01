# Registro de cambios de los contratos

Todo cambio a un contrato después de su primera versión se anota aquí, con fecha, API, qué cambió, por qué y quién lo hizo. Si el cambio rompe a los clientes, sube la versión mayor de la ruta (`/api/v2`).

## 1.0.0, 14 de noviembre de 2026

Primera versión de los seis contratos, diseñados antes de la implementación.

- Identidad: registro, inicio de sesión, usuarios (CRUD completo) y roles.
- Catálogo: libros, autores y categorías (CRUD completo), búsqueda, consulta por ISBN a Open Library y operaciones internas de stock.
- Préstamos: solicitud, consulta, devolución y listado de préstamos por vencer.
- Reservas: creación, consulta, cancelación, retiro y activación al devolverse el libro.
- Multas: consulta, pago, anulación con motivo, configuración (activa o no, y monto diario) y operaciones internas.
- Notificaciones: bandeja de avisos, marcar como leído, eliminar, creación interna y generación de avisos de vencimiento.
- Decisión registrada: la suspensión por atraso siempre se aplica; la multa en dinero es opcional y se activa o desactiva en la configuración de Multas.
