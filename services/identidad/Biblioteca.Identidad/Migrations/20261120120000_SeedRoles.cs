using Biblioteca.Identidad.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biblioteca.Identidad.Migrations
{
    /// <summary>
    /// Inserts the two application roles. Registration needs the "Lector" role to exist,
    /// and the first administrator is created by promoting a registered user to "Administrador".
    /// The statements are idempotent so they are safe on databases where the roles already exist.
    /// </summary>
    [DbContext(typeof(BibliotecaDbContext))]
    [Migration("20261120120000_SeedRoles")]
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Administrador is inserted first so it gets Id 1 on a fresh database, then Lector gets Id 2.
            migrationBuilder.Sql(
                "IF NOT EXISTS (SELECT 1 FROM Roles WHERE Nombre = 'Administrador') " +
                "INSERT INTO Roles (Nombre) VALUES ('Administrador');");
            migrationBuilder.Sql(
                "IF NOT EXISTS (SELECT 1 FROM Roles WHERE Nombre = 'Lector') " +
                "INSERT INTO Roles (Nombre) VALUES ('Lector');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "DELETE FROM Roles WHERE Nombre IN ('Administrador', 'Lector') " +
                "AND Id NOT IN (SELECT RolId FROM Usuarios);");
        }
    }
}
