# Diagramas de secuencia (login, préstamo y devolución)

Tres flujos clave. El login valida credenciales con BCrypt y devuelve un JWT con el rol. El préstamo valida el límite de 3 préstamos y la suspensión por préstamo vencido, consulta las multas pendientes y descuenta el stock; si Multas no responde continúa con una advertencia, y si Catálogo no responde devuelve 503, ambos con un tiempo de espera de 3 segundos (RNF-05). La devolución repone el stock, aplica la sanción por atraso (con multa solo si está activada), activa la primera reserva pendiente y genera avisos; si Multas o Reservas no responden, la devolución igual se registra y la respuesta trae una advertencia.

Versión 1.0, 14 de noviembre de 2026. Los diagramas están escritos en Mermaid y se ven directamente en GitHub; las imágenes PNG de esta carpeta son su exportación.

## Inicio de sesión

```mermaid
sequenceDiagram
    actor L as Lector
    participant W as Cliente web
    participant I as API Identidad
    participant D as IdentidadDB
    L->>W: Ingresa correo y contraseña
    W->>I: POST /api/v1/auth/login
    I->>D: Busca el usuario por correo
    D-->>I: Usuario con su rol
    alt Credenciales válidas
        I->>I: Verifica la contraseña (BCrypt)
        I->>I: Genera el token JWT con el rol
        I-->>W: 200 token, expiración y rol
        W->>W: Guarda el token de la sesión
        W-->>L: Muestra la vista según el rol
    else Credenciales inválidas
        I-->>W: 401 problema (ProblemDetails)
        W-->>L: Muestra el mensaje de error
    end
    Note over W,I: Las siguientes peticiones llevan Authorization: Bearer token
```

![Diagramas de secuencia (login, préstamo y devolución)](05a-secuencia-login.png)

## Solicitud de préstamo

```mermaid
sequenceDiagram
    actor L as Lector
    participant W as Cliente web
    participant P as API Préstamos
    participant M as API Multas
    participant C as API Catálogo
    participant D as PrestamosDB
    L->>W: Solicita un libro
    W->>P: POST /api/v1/prestamos (libroId, Bearer)
    P->>P: Valida el JWT y el rol Lector
    P->>D: Cuenta préstamos activos y vencidos del Lector
    alt Tiene 3 activos o un préstamo vencido
        P-->>W: 409 límite alcanzado o suspensión
    else Puede pedir prestado
        P->>M: GET sanciones pendientes (clave de servicio, 3 s)
        alt Multas no responde
            M--xP: Tiempo agotado
            P->>P: Continúa con una advertencia (RNF-05)
        else Multas responde
            M-->>P: tienePendientes
        end
        alt Tiene multas pendientes
            P-->>W: 409 multas pendientes
        else Sin multas pendientes
            P->>C: POST descuento de stock (clave de servicio, 3 s)
            alt Sin stock
                C-->>P: 409 sin stock
                P-->>W: 409 sin stock, puede reservar
            else Catálogo no responde
                C--xP: Tiempo agotado
                P-->>W: 503 servicio no disponible
            else Stock descontado
                C-->>P: 200 stock restante
                P->>D: Inserta el préstamo (vence en 14 días)
                P-->>W: 201 préstamo creado
                W-->>L: Confirma el préstamo y la fecha de entrega
            end
        end
    end
```

![Diagramas de secuencia (login, préstamo y devolución)](05b-secuencia-prestamo.png)

## Devolución con multa o reserva

```mermaid
sequenceDiagram
    actor A as Administrador
    participant W as Cliente web
    participant P as API Préstamos
    participant C as API Catálogo
    participant M as API Multas
    participant R as API Reservas
    participant N as API Notificaciones
    A->>W: Registra la devolución
    W->>P: POST /api/v1/prestamos/{id}/devolucion (Bearer)
    P->>P: Valida el JWT y el rol Administrador
    P->>P: Marca el préstamo como devuelto y calcula los días de atraso
    P->>C: POST reposición de stock (clave de servicio, 3 s)
    C-->>P: 200 stock actualizado
    opt Hay días de atraso
        P->>M: POST /internal/multas (prestamoId, usuarioId, días)
        M->>M: Lee la configuración de multa
        alt Multa activada
            M->>M: Crea la multa Pendiente (días x monto diario)
            M->>N: POST aviso de multa registrada
        else Multa desactivada
            M->>M: No crea multa, solo rigió la suspensión
        end
        M-->>P: 201 con la multa o 204 sin multa
    end
    P->>R: POST libro devuelto (clave de servicio, 3 s)
    R->>R: Pasa a Disponible la primera reserva Pendiente (48 h)
    opt Había una reserva pendiente
        R->>N: POST aviso de reserva disponible
    end
    R-->>P: 200 con la reserva o 204 sin reservas
    P-->>W: 200 devolución, multa, reserva y advertencias
    W-->>A: Muestra el resultado de la devolución
    Note over P,R: Si Multas o Reservas no responden, la devolución se registra igual y la respuesta trae una advertencia
```

![Diagramas de secuencia (login, préstamo y devolución)](05c-secuencia-devolucion.png)
