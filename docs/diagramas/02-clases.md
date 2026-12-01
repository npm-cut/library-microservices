# Diagrama de clases del dominio

Presenta las diez clases del negocio, sus atributos, sus métodos principales y los cuatro estados enumerados. Un Rol tiene muchos Usuarios; un Autor y una Categoría agrupan Libros; un Usuario solicita Préstamos, realiza Reservas, adeuda Multas y recibe Avisos; un Préstamo puede generar una Multa; y la configuración de la multa (activa o no, y monto diario) vive en ConfiguracionMulta. Al implementar, cada clase pertenece a una sola API (Identidad: Rol y Usuario; Catálogo: Autor, Categoría y Libro; Préstamos: Prestamo; Reservas: Reserva; Multas: Multa y ConfiguracionMulta; Notificaciones: Aviso), por lo que las relaciones entre APIs se guardan solo como identificadores.

Versión 1.0, 14 de noviembre de 2026. Los diagramas están escritos en Mermaid y se ven directamente en GitHub; las imágenes PNG de esta carpeta son su exportación.

```mermaid
classDiagram
    direction LR
    class Rol {
        +int Id
        +string Nombre
    }
    class Usuario {
        +int Id
        +string Nombre
        +string Email
        +string PasswordHash
        +int RolId
        +bool Activo
    }
    class Autor {
        +int Id
        +string Nombre
    }
    class Categoria {
        +int Id
        +string Nombre
    }
    class Libro {
        +int Id
        +string Titulo
        +string Isbn
        +int AnioPublicacion
        +int Stock
        +int AutorId
        +int CategoriaId
        +HayStock() bool
    }
    class Prestamo {
        +int Id
        +int UsuarioId
        +int LibroId
        +date FechaPrestamo
        +date FechaVencimiento
        +date FechaDevolucion
        +EstadoPrestamo Estado
        +EstaVencido() bool
        +DiasDeAtraso() int
    }
    class Reserva {
        +int Id
        +int UsuarioId
        +int LibroId
        +date FechaReserva
        +date FechaExpiracion
        +EstadoReserva Estado
        +Activar()
        +Cancelar()
        +HaExpirado() bool
    }
    class Multa {
        +int Id
        +int PrestamoId
        +int UsuarioId
        +int DiasAtraso
        +decimal MontoDiario
        +decimal Monto
        +EstadoMulta Estado
        +string MotivoAnulacion
        +Pagar()
        +Anular(motivo)
    }
    class ConfiguracionMulta {
        +int Id
        +bool MultaActiva
        +decimal MontoDiario
    }
    class Aviso {
        +int Id
        +int UsuarioId
        +TipoAviso Tipo
        +string Mensaje
        +bool Leido
        +datetime FechaCreacion
        +MarcarLeido()
    }
    class EstadoPrestamo {
        <<enumeration>>
        Activo
        Devuelto
    }
    class EstadoReserva {
        <<enumeration>>
        Pendiente
        Disponible
        Retirada
        Cancelada
        Expirada
    }
    class EstadoMulta {
        <<enumeration>>
        Pendiente
        Pagada
        Anulada
    }
    class TipoAviso {
        <<enumeration>>
        PorVencer
        MultaRegistrada
        ReservaDisponible
    }
    Rol "1" --> "0..*" Usuario : tiene
    Autor "1" --> "0..*" Libro : escribe
    Categoria "1" --> "0..*" Libro : clasifica
    Usuario "1" --> "0..*" Prestamo : solicita
    Libro "1" --> "0..*" Prestamo : se presta en
    Usuario "1" --> "0..*" Reserva : realiza
    Libro "1" --> "0..*" Reserva : es reservado en
    Prestamo "1" --> "0..1" Multa : puede generar
    Usuario "1" --> "0..*" Multa : adeuda
    Usuario "1" --> "0..*" Aviso : recibe
    Prestamo --> EstadoPrestamo
    Reserva --> EstadoReserva
    Multa --> EstadoMulta
    Aviso --> TipoAviso
```

![Diagrama de clases del dominio](02-clases.png)
