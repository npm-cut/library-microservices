# Diagramas entidad-relación (una base de datos por API)

Cada API tiene su propia base de datos, por lo que hay seis diagramas. Solo Identidad y Catálogo tienen claves foráneas reales, porque sus tablas viven en la misma base. Los campos UsuarioId, LibroId y PrestamoId de las demás APIs son referencias lógicas: no hay llave foránea entre bases, y la consistencia la mantienen las llamadas entre servicios. Las restricciones únicas (UK) son el correo, el nombre del rol, el ISBN, el nombre de la categoría y el préstamo de cada multa.

Versión 1.0, 14 de noviembre de 2026. Los diagramas están escritos en Mermaid y se ven directamente en GitHub; las imágenes PNG de esta carpeta son su exportación.

## API Identidad

```mermaid
erDiagram
    ROLES ||--o{ USUARIOS : "tiene"
    ROLES {
        int Id PK
        string Nombre UK
    }
    USUARIOS {
        int Id PK
        string Nombre
        string Email UK
        string PasswordHash
        int RolId FK
        bool Activo
        datetime FechaCreacion
    }
```

![Diagramas entidad-relación (una base de datos por API)](03a-er-identidad.png)

## API Catálogo

```mermaid
erDiagram
    AUTORES ||--o{ LIBROS : "escribe"
    CATEGORIAS ||--o{ LIBROS : "clasifica"
    AUTORES {
        int Id PK
        string Nombre
    }
    CATEGORIAS {
        int Id PK
        string Nombre UK
    }
    LIBROS {
        int Id PK
        string Titulo
        string Isbn UK
        int AnioPublicacion
        int Stock
        int AutorId FK
        int CategoriaId FK
    }
```

![Diagramas entidad-relación (una base de datos por API)](03b-er-catalogo.png)

## API Préstamos

```mermaid
erDiagram
    PRESTAMOS {
        int Id PK
        int UsuarioId "referencia logica a Identidad"
        int LibroId "referencia logica a Catalogo"
        date FechaPrestamo
        date FechaVencimiento
        date FechaDevolucion "nulo si sigue activo"
        string Estado "Activo o Devuelto"
    }
```

![Diagramas entidad-relación (una base de datos por API)](03c-er-prestamos.png)

## API Reservas

```mermaid
erDiagram
    RESERVAS {
        int Id PK
        int UsuarioId "referencia logica a Identidad"
        int LibroId "referencia logica a Catalogo"
        datetime FechaReserva
        datetime FechaExpiracion "se fija al pasar a Disponible"
        string Estado "Pendiente, Disponible, Retirada, Cancelada o Expirada"
    }
```

![Diagramas entidad-relación (una base de datos por API)](03d-er-reservas.png)

## API Multas

```mermaid
erDiagram
    MULTAS {
        int Id PK
        int PrestamoId UK "referencia logica a Prestamos"
        int UsuarioId "referencia logica a Identidad"
        int DiasAtraso
        decimal MontoDiario
        decimal Monto
        string Estado "Pendiente, Pagada o Anulada"
        string MotivoAnulacion "obligatorio al anular"
        datetime FechaCreacion
    }
    CONFIGURACION_MULTA {
        int Id PK
        bool MultaActiva
        decimal MontoDiario
    }
```

![Diagramas entidad-relación (una base de datos por API)](03e-er-multas.png)

## API Notificaciones

```mermaid
erDiagram
    AVISOS {
        int Id PK
        int UsuarioId "referencia logica a Identidad"
        string Tipo "PorVencer, MultaRegistrada o ReservaDisponible"
        string Mensaje
        bool Leido
        datetime FechaCreacion
    }
```

![Diagramas entidad-relación (una base de datos por API)](03f-er-notificaciones.png)
