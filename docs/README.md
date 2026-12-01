# Documentación de diseño

Documentación técnica del sistema de biblioteca (seis APIs en ASP.NET Core y un cliente web en React). **Está escrita en español**, igual que el dominio del código (Libro, Préstamo, Reserva, Multa, Aviso).

| Tema | Dónde está |
|---|---|
| Casos de uso | `diagramas/01-casos-de-uso.md` |
| Diagrama de clases | `diagramas/02-clases.md` |
| Entidad-relación (uno por API) | `diagramas/03-entidad-relacion.md` |
| Arquitectura (contexto y contenedores) | `diagramas/04-arquitectura.md` |
| Secuencias (login, préstamo, devolución, errores) | `diagramas/05-secuencia.md`, `diagramas/05d-secuencia-errores.md` |
| Estados (reserva, préstamo y multa) | `diagramas/06-estados.md` |
| Despliegue | `diagramas/07-despliegue.md` |
| Contratos OpenAPI de las seis APIs | `contratos/*.openapi.yaml` y `contratos/CHANGELOG.md` |
| Decisiones de arquitectura (ADR-001 a ADR-003) | `adr/` |
| Matriz de trazabilidad | `trazabilidad.md` |
| Ejecución con Docker | `docker.md` |

Cada archivo de `diagramas/` incluye el código Mermaid (GitHub lo dibuja directamente) y la imagen exportada.

English overview, architecture and run instructions: see the [root README](../README.md).
