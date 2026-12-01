using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Multas.Models;

public partial class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext()
    {
    }

    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Multa> Multas { get; set; }

    public virtual DbSet<ConfiguracionMulta> ConfiguracionMultas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Multa>(entity =>
        {
            entity.Property(e => e.Estado).HasMaxLength(20).HasDefaultValue("Pendiente");
            entity.Property(e => e.MotivoAnulacion).HasMaxLength(250);
            entity.Property(e => e.MontoDiario).HasPrecision(10, 2);
            entity.Property(e => e.Monto).HasPrecision(12, 2);

            entity.HasIndex(e => e.PrestamoId).IsUnique();
            entity.HasIndex(e => e.UsuarioId);
        });

        modelBuilder.Entity<ConfiguracionMulta>(entity =>
        {
            entity.Property(e => e.MontoDiario).HasPrecision(10, 2);

            // Configuracion inicial: multa en dinero desactivada
            entity.HasData(new ConfiguracionMulta { Id = 1, MultaActiva = false, MontoDiario = 500m });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
