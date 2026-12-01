# Diagramas de arquitectura (contexto y contenedores)

El primer diagrama (contexto) ubica al sistema entre sus usuarios y su único sistema externo, Open Library. El segundo (contenedores) muestra el cliente React, las seis APIs de ASP.NET Core con su base de datos propia, y las llamadas entre servicios: Préstamos consulta a Catálogo (stock), a Multas (sanciones) y a Reservas (libro devuelto); Reservas consulta a Catálogo si el libro existe y no tiene stock; Reservas y Multas crean avisos en Notificaciones; Notificaciones consulta a Préstamos los que están por vencer; y Catálogo consulta a Open Library por ISBN. El cliente se autentica con JWT, y las llamadas internas entre APIs usan una clave de servicio guardada en variables de entorno. Todo se ejecuta con docker compose.

Versión 1.0, 14 de noviembre de 2026. Los diagramas están escritos en Mermaid y se ven directamente en GitHub; las imágenes PNG de esta carpeta son su exportación.

## Contexto

```mermaid
flowchart LR
    Lector(["Lector<br/>consulta el catálogo, pide préstamos y reservas"])
    Admin(["Administrador<br/>gestiona catálogo, usuarios y devoluciones"])
    SIS["Sistema de Biblioteca<br/>cliente web y seis APIs"]
    OL[["Open Library<br/>API pública de libros (externa)"]]
    Lector -->|"usa por navegador"| SIS
    Admin -->|"usa por navegador"| SIS
    SIS -->|"consulta datos por ISBN"| OL
```

![Diagramas de arquitectura (contexto y contenedores)](04a-arquitectura-contexto.png)

## Contenedores

```mermaid
flowchart TB
    Lector(["Lector"])
    Admin(["Administrador"])
    Web["Cliente web<br/>React"]
    Lector --> Web
    Admin --> Web

    subgraph SIS["Sistema de Biblioteca (docker compose)"]
        ID["API Identidad<br/>ASP.NET Core :5001"]
        CAT["API Catálogo<br/>ASP.NET Core :5002"]
        PRE["API Préstamos<br/>ASP.NET Core :5003"]
        RES["API Reservas<br/>ASP.NET Core :5004"]
        MUL["API Multas<br/>ASP.NET Core :5005"]
        NOT["API Notificaciones<br/>ASP.NET Core :5006"]
        DB1[("IdentidadDB")]
        DB2[("CatalogoDB")]
        DB3[("PrestamosDB")]
        DB4[("ReservasDB")]
        DB5[("MultasDB")]
        DB6[("NotificacionesDB")]
    end
    OL[["Open Library<br/>(externa)"]]

    Web -->|"HTTPS + JWT"| ID
    Web -->|"HTTPS + JWT"| CAT
    Web -->|"HTTPS + JWT"| PRE
    Web -->|"HTTPS + JWT"| RES
    Web -->|"HTTPS + JWT"| MUL
    Web -->|"HTTPS + JWT"| NOT

    ID --- DB1
    CAT --- DB2
    PRE --- DB3
    RES --- DB4
    MUL --- DB5
    NOT --- DB6

    PRE -->|"stock y disponibilidad"| CAT
    PRE -->|"sanciones y multa por atraso"| MUL
    PRE -->|"libro devuelto"| RES
    RES -->|"existencia y stock del libro"| CAT
    RES -->|"aviso de reserva"| NOT
    MUL -->|"aviso de multa"| NOT
    NOT -->|"préstamos por vencer"| PRE
    CAT -->|"datos por ISBN"| OL
```

![Diagramas de arquitectura (contexto y contenedores)](04b-arquitectura-contenedores.png)
