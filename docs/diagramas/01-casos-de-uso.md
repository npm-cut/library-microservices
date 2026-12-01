# Diagrama de casos de uso

Muestra qué puede hacer cada actor con el sistema, agrupado por API. El Lector consulta el catálogo, pide préstamos y reservas y revisa sus multas y avisos. El Administrador gestiona el catálogo, los usuarios, las devoluciones y las multas. Open Library participa solo al completar datos por ISBN y el Planificador de tareas dispara la detección de préstamos por vencer. Las flechas punteadas indican include (el caso siempre usa a otro) y extend (el caso se activa solo en ciertas condiciones). Un préstamo siempre verifica disponibilidad y sanciones vigentes (UC-12), que son la suspensión por atraso y las multas pendientes. Las historias HU-01 a HU-17 de la ERS salen de estos casos.

Versión 1.0, 14 de noviembre de 2026. Los diagramas están escritos en Mermaid y se ven directamente en GitHub; las imágenes PNG de esta carpeta son su exportación.

```mermaid
%% Diagrama de casos de uso - Sistema de Biblioteca
%% Mermaid no tiene diagrama UML de casos de uso nativo: se representa con un flowchart.
%% Actores = rectángulos con doble borde; casos de uso = óvalos; include/extend = flechas punteadas.
flowchart LR
    Lector[["«actor»<br/>Lector"]]
    Admin[["«actor»<br/>Administrador"]]
    OL[["«actor externo»<br/>Open Library (API pública)"]]
    PL[["«actor»<br/>Planificador de tareas"]]

    subgraph SYS["Sistema de Biblioteca"]

        subgraph IDE["Identidad (API 1)"]
            UC01(["UC-01 Registrarse"])
            UC02(["UC-02 Iniciar sesión"])
            UC03(["UC-03 Gestionar usuarios y roles"])
        end

        subgraph CAT["Catálogo (API 2)"]
            UC04(["UC-04 Consultar catálogo"])
            UC05(["UC-05 Buscar libros"])
            UC06(["UC-06 Gestionar libros"])
            UC07(["UC-07 Gestionar autores"])
            UC08(["UC-08 Gestionar categorías"])
            UC09(["UC-09 Completar datos por ISBN"])
        end

        subgraph PRE["Préstamos (API 3)"]
            UC10(["UC-10 Solicitar préstamo"])
            UC11(["UC-11 Verificar disponibilidad"])
            UC12(["UC-12 Verificar sanciones vigentes"])
            UC13(["UC-13 Consultar mis préstamos"])
            UC14(["UC-14 Registrar devolución"])
            UC15(["UC-15 Consultar todos los préstamos"])
        end

        subgraph RES["Reservas (API 4)"]
            UC16(["UC-16 Reservar libro sin stock"])
            UC17(["UC-17 Consultar y cancelar reservas"])
            UC18(["UC-18 Activar reserva al devolver"])
        end

        subgraph MUL["Multas (API 5)"]
            UC19(["UC-19 Aplicar sanción por atraso"])
            UC20(["UC-20 Consultar mis multas"])
            UC21(["UC-21 Gestionar multas"])
        end

        subgraph NOTI["Notificaciones (API 6)"]
            UC22(["UC-22 Generar aviso"])
            UC23(["UC-23 Consultar mis avisos"])
            UC24(["UC-24 Detectar préstamos por vencer"])
        end
    end

    %% Asociaciones del Lector
    Lector --- UC01
    Lector --- UC02
    Lector --- UC04
    Lector --- UC05
    Lector --- UC10
    Lector --- UC13
    Lector --- UC16
    Lector --- UC17
    Lector --- UC20
    Lector --- UC23

    %% Asociaciones del Administrador
    Admin --- UC02
    Admin --- UC03
    Admin --- UC04
    Admin --- UC06
    Admin --- UC07
    Admin --- UC08
    Admin --- UC14
    Admin --- UC15
    Admin --- UC17
    Admin --- UC21
    Admin --- UC23

    %% Actores externos
    OL --- UC09
    PL --- UC24

    %% Relaciones include y extend
    UC05 -.->|"«extend»"| UC04
    UC09 -.->|"«extend»"| UC06
    UC10 -.->|"«include»"| UC11
    UC10 -.->|"«include»"| UC12
    UC19 -.->|"«extend»"| UC14
    UC18 -.->|"«extend»"| UC14
    UC19 -.->|"«include»"| UC22
    UC18 -.->|"«include»"| UC22
    UC24 -.->|"«include»"| UC22
```

![Diagrama de casos de uso](01-casos-de-uso.png)
