# Diagramas de secuencia de error

Complementan los tres flujos de `05-secuencia.md` con los casos de error que maneja el sistema: sesión vencida, permiso insuficiente y API de apoyo caída. Versión 1.0, 21 de noviembre de 2026.

## Token vencido

Cuando el token vence, cualquier API responde 401. El cliente borra la sesión y lleva al lector al login con un aviso. El cliente también cierra la sesión solo, con un temporizador, cuando el token llega a su fecha de expiración.

```mermaid
sequenceDiagram
    actor L as Lector
    participant C as Cliente React
    participant A as Cualquier API

    L->>C: Abre una pantalla
    C->>A: GET /api/v1/... con el token vencido
    A-->>C: 401 Unauthorized
    C->>C: Borra la sesión guardada
    C-->>L: Va al login y muestra Tu sesión expiró
```

## Permiso insuficiente

El rol viaja en el token. Si un Lector intenta una operación de Administrador, la API responde 403 y el cliente muestra el mensaje en pantalla. El menú del cliente ya oculta estas opciones, pero la API es la que decide.

```mermaid
sequenceDiagram
    actor L as Lector
    participant C as Cliente React
    participant R as Reservas

    L->>C: Intenta registrar un retiro
    C->>R: POST /api/v1/reservas/id/retiro con el token del Lector
    R->>R: Valida el rol del token
    R-->>C: 403 Forbidden
    C-->>L: Muestra No tienes permiso para hacer esto
```

## Una API cae durante un préstamo

Cada llamada entre APIs tiene un tiempo máximo de 3 segundos. Si falla una API de apoyo (Multas), el préstamo continúa con una advertencia. Si falla una API necesaria (Catálogo), no se puede confirmar el stock y la respuesta es 503.

```mermaid
sequenceDiagram
    actor L as Lector
    participant C as Cliente React
    participant P as Préstamos
    participant M as Multas
    participant K as Catálogo

    L->>C: Pide un préstamo
    C->>P: POST /api/v1/prestamos
    P->>M: Consulta multas pendientes
    alt Multas responde con pendientes
        M-->>P: Hay multas pendientes
        P-->>C: 409 Conflict
    else Multas no responde en 3 segundos
        P->>P: Continúa con una advertencia
    else Multas responde sin pendientes
        M-->>P: Sin multas pendientes
    end
    P->>K: Descuenta el stock
    alt Catálogo no responde en 3 segundos
        P-->>C: 503 Servicio no disponible
        C-->>L: Muestra el error
    else Catálogo responde
        K-->>P: Stock actualizado
        P-->>C: 201 con el préstamo y las advertencias
        C-->>L: Muestra el préstamo registrado
    end
```