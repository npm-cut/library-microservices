# Diagramas de estados

Muestran cómo cambian de estado las tres entidades con ciclo de vida del sistema: la reserva, el préstamo y la multa. Versión 1.0, 21 de noviembre de 2026.

## Reserva (API Reservas)

Una reserva nace *Pendiente* cuando el libro no tiene stock. Al devolverse un ejemplar, Préstamos activa la primera reserva pendiente y pasa a *Disponible* con 48 horas para retirarla. La expiración se aplica al consultar la reserva.

```mermaid
stateDiagram-v2
    [*] --> Pendiente: Lector reserva un libro sin stock
    Pendiente --> Disponible: Se devuelve un ejemplar
    Pendiente --> Cancelada: Lector cancela
    Disponible --> Retirada: Administrador registra el retiro
    Disponible --> Cancelada: Lector cancela
    Disponible --> Expirada: Pasan 48 horas sin retiro
    Retirada --> [*]
    Cancelada --> [*]
    Expirada --> [*]
```

## Préstamo (API Préstamos)

El préstamo dura 14 días. El estado *Vencido* no se guarda: se calcula al consultar, cuando la fecha de vencimiento ya pasó y el libro no se ha devuelto. Un préstamo vencido suspende al lector hasta que lo devuelva.

```mermaid
stateDiagram-v2
    [*] --> Activo: Lector pide el préstamo
    Activo --> Devuelto: Devolución dentro del plazo
    Activo --> Vencido: Pasa la fecha de vencimiento
    Vencido --> Devuelto: Devolución con atraso
    Devuelto --> [*]
```

Al devolver con atraso se registra la sanción: el lector queda suspendido mientras el préstamo está vencido y, si la multa en dinero está activada, se genera una multa.

## Multa (API Multas)

La multa se crea *Pendiente* al devolver con atraso, si la multa en dinero está activada. Mientras esté pendiente, el lector no puede pedir nuevos préstamos.

```mermaid
stateDiagram-v2
    [*] --> Pendiente: Devolución con atraso
    Pendiente --> Pagada: Administrador registra el pago
    Pendiente --> Anulada: Administrador anula con un motivo
    Pagada --> [*]
    Anulada --> [*]
```