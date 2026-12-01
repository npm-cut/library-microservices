# Diagrama de despliegue

Muestra dónde corre cada pieza en el entorno de ejecución local descrito en el README. El navegador solo habla con el servidor de Vite (puerto 5173), que redirige cada prefijo `/svc/<api>` a su API. Cada API usa su propia base en la instancia de SQL Server y las APIs se llaman entre sí por HTTP con la cabecera `X-Service-Key`. Versión 1.0, 21 de noviembre de 2026.

```mermaid
flowchart LR
    subgraph NAV["Navegador del usuario"]
        UI["Cliente React"]
    end

    subgraph PC["Equipo de ejecución"]
        VITE["Servidor Vite :5173<br/>proxy /svc/nombre-de-la-api"]

        subgraph APIS["Procesos .NET 10"]
            IDE["Identidad :5001"]
            CAT["Catálogo :5002"]
            PRE["Préstamos :5003"]
            RES["Reservas :5004"]
            MUL["Multas :5005"]
            NOT["Notificaciones :5006"]
        end

        subgraph SQL["SQL Server Express"]
            DB1[("IdentidadDB")]
            DB2[("CatalogoDB")]
            DB3[("PrestamosDB")]
            DB4[("ReservasDB")]
            DB5[("MultasDB")]
            DB6[("NotificacionesDB")]
        end
    end

    OL["Open Library<br/>API pública externa"]

    UI -->|HTTP| VITE
    VITE --> IDE
    VITE --> CAT
    VITE --> PRE
    VITE --> RES
    VITE --> MUL
    VITE --> NOT

    IDE --> DB1
    CAT --> DB2
    PRE --> DB3
    RES --> DB4
    MUL --> DB5
    NOT --> DB6

    PRE -->|stock| CAT
    PRE -->|multas pendientes| MUL
    PRE -->|activar reserva| RES
    RES -->|consulta de libro| CAT
    RES -->|aviso| NOT
    MUL -->|aviso| NOT
    NOT -->|préstamos por vencer| PRE
    CAT -->|HTTPS 3 s| OL
```