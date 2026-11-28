using Microsoft.EntityFrameworkCore;
namespace ServicioTecnicoApp.Api.Datos;

public class TallerContext(DbContextOptions<TallerContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Orden> Ordenes => Set<Orden>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Usuario>().HasIndex(x => x.Cuenta).IsUnique();
        model.Entity<Usuario>().Property(x => x.Cuenta).HasMaxLength(60);
        model.Entity<Usuario>().Property(x => x.Nombre).HasMaxLength(100);
        model.Entity<Usuario>().Property(x => x.Rol).HasMaxLength(30);
        model.Entity<Cliente>().Property(x => x.Nombre).HasMaxLength(100);
        model.Entity<Cliente>().Property(x => x.Telefono).HasMaxLength(20);
        model.Entity<Equipo>().HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Orden>().HasOne(x => x.Equipo).WithMany().HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Orden>().HasOne(x => x.Tecnico).WithMany().HasForeignKey(x => x.TecnicoId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Orden>().Property(x => x.Version).IsConcurrencyToken();
        model.Entity<Orden>().HasIndex(x => new { x.TecnicoId, x.Estado });
    }
}
