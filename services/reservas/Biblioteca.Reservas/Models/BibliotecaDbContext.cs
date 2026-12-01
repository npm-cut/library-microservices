using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Reservas.Models;

public class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reserva>(e =>
        {
            e.ToTable("Reservas");
            e.HasKey(r => r.Id);
            e.Property(r => r.Estado).HasMaxLength(20).IsRequired();
            e.HasIndex(r => new { r.LibroId, r.Estado });
            e.HasIndex(r => r.UsuarioId);
        });
    }
}
