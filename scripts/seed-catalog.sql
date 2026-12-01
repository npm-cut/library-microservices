/* Optional sample data for the catalog database.
   Run it AFTER the migrations have created the tables and only on empty tables:
   sqlcmd -S ".\SQLEXPRESS" -E -C -i scripts\seed-catalog.sql
   Users are not seeded here: passwords are hashed with BCrypt, so create them through
   the API (POST /api/v1/Auth/register). */

USE CatalogoDB;
GO

INSERT INTO Autores (Nombre, Nacionalidad) VALUES
    ('Gabriel García Márquez', 'Colombiana'),
    ('Isabel Allende',         'Chilena'),
    ('Pablo Neruda',           'Chilena'),
    ('Julio Cortázar',         'Argentina');

INSERT INTO Categorias (Nombre) VALUES ('Novela'), ('Poesía'), ('Cuento');

INSERT INTO Libros (Titulo, Isbn, AnioPublicacion, Stock, AutorId, CategoriaId) VALUES
    ('Cien años de soledad',                            '9780000000001', 1967, 5, 1, 1),
    ('La casa de los espíritus',                        '9780000000002', 1982, 3, 2, 1),
    ('Veinte poemas de amor y una canción desesperada', '9780000000003', 1924, 4, 3, 2),
    ('Rayuela',                                         '9780000000004', 1963, 2, 4, 1);
GO
