using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Notificaciones.Models;

public class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

    public DbSet<Aviso> Avisos => Set<Aviso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aviso>(e =>
        {
            e.ToTable("Avisos");
            e.HasKey(a => a.Id);
            e.Property(a => a.Tipo).HasMaxLength(30).IsRequired();
            e.Property(a => a.Mensaje).HasMaxLength(250).IsRequired();
            e.HasIndex(a => new { a.UsuarioId, a.Leido });
        });
    }
}
