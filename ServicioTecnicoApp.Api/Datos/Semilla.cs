using Microsoft.EntityFrameworkCore;
using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Api.Datos;

public static class Semilla
{
    public static async Task CrearAsync(TallerContext db, IConfiguration config)
    {
        if (await db.Usuarios.AnyAsync()) return;
        var admin = config["Seed:ClaveAdministrador"];
        var tecnico = config["Seed:ClaveTecnico"];
        if (string.IsNullOrEmpty(admin) || admin.Length < 10 || string.IsNullOrEmpty(tecnico) || tecnico.Length < 10)
            throw new InvalidOperationException("Configura Seed:ClaveAdministrador y Seed:ClaveTecnico con al menos 10 caracteres.");
        await using var tx = await db.Database.BeginTransactionAsync();
        var a = new Usuario { Cuenta = "admin", Nombre = "Administración", Rol = "Administrador", ClaveHash = BCrypt.Net.BCrypt.HashPassword(admin) };
        var t1 = new Usuario { Cuenta = "tecnico1", Nombre = "Gustavo Moreno", ClaveHash = BCrypt.Net.BCrypt.HashPassword(tecnico) };
        var t2 = new Usuario { Cuenta = "tecnico2", Nombre = "Daniela Ruiz", ClaveHash = BCrypt.Net.BCrypt.HashPassword(tecnico) };
        var c1 = new Cliente { Nombre = "Laura Sánchez", Telefono = "8441234567" };
        var c2 = new Cliente { Nombre = "Roberto Pérez", Telefono = "8447654321" };
        db.AddRange(a, t1, t2, c1, c2);
        await db.SaveChangesAsync();
        var e1 = new Equipo { ClienteId = c1.Id, Tipo = "Laptop", Marca = "Lenovo", Modelo = "IdeaPad 5", Serie = "DEMO-001" };
        var e2 = new Equipo { ClienteId = c2.Id, Tipo = "Celular", Marca = "Samsung", Modelo = "Galaxy A", Serie = "DEMO-002" };
        db.AddRange(e1, e2);
        await db.SaveChangesAsync();
        var ahora = DateTime.UtcNow;
        db.Ordenes.AddRange(
            new Orden { EquipoId = e1.Id, TecnicoId = t1.Id, Falla = "No enciende al conectar el cargador.", Estado = EstadoOrden.Pendiente, CreadaEn = ahora, ModificadaEn = ahora },
            new Orden { EquipoId = e2.Id, TecnicoId = t2.Id, Falla = "La pantalla no responde al tacto.", Estado = EstadoOrden.Pendiente, CreadaEn = ahora, ModificadaEn = ahora });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
