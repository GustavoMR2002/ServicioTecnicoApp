using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ServicioTecnicoApp.Api.Datos;
using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Api.Endpoints;

public static class Catalogos
{
    public static void MapCatalogos(this WebApplication app)
    {
        var clientes = app.MapGroup("/api/clientes").RequireAuthorization("Administrador");
        clientes.MapGet("", async (TallerContext db) => await db.Clientes.OrderBy(x => x.Nombre)
            .Select(x => new ClienteDto(x.Id, x.Nombre, x.Telefono)).ToListAsync());
        clientes.MapPost("", async (ClienteSolicitud dato, TallerContext db) =>
        {
            if (!ClienteValido(dato)) return Results.BadRequest(new { mensaje = "Nombre de 3 a 100 caracteres y teléfono de 10 a 15 dígitos." });
            var cliente = new Cliente { Nombre = dato.Nombre.Trim(), Telefono = dato.Telefono.Trim() };
            db.Clientes.Add(cliente); await db.SaveChangesAsync();
            return Results.Created($"/api/clientes/{cliente.Id}", new ClienteDto(cliente.Id, cliente.Nombre, cliente.Telefono));
        });
        clientes.MapPut("/{id:int}", async (int id, ClienteSolicitud dato, TallerContext db) =>
        {
            if (!ClienteValido(dato)) return Results.BadRequest(new { mensaje = "Revisa nombre y teléfono (10 a 15 dígitos)." });
            var cliente = await db.Clientes.FindAsync(id);
            if (cliente is null) return Results.NotFound();
            cliente.Nombre = dato.Nombre.Trim(); cliente.Telefono = dato.Telefono.Trim();
            await db.SaveChangesAsync(); return Results.Ok(new ClienteDto(cliente.Id, cliente.Nombre, cliente.Telefono));
        });
        clientes.MapDelete("/{id:int}", async (int id, TallerContext db) =>
        {
            var cliente = await db.Clientes.FindAsync(id);
            if (cliente is null) return Results.NotFound();
            if (await db.Equipos.AnyAsync(x => x.ClienteId == id)) return Results.Conflict(new { mensaje = "El cliente tiene equipos registrados." });
            db.Clientes.Remove(cliente); await db.SaveChangesAsync(); return Results.NoContent();
        });
        var equipos = app.MapGroup("/api/equipos").RequireAuthorization("Administrador");
        equipos.MapGet("", async (TallerContext db) => await db.Equipos.Include(x => x.Cliente).OrderBy(x => x.Id)
            .Select(x => new EquipoDto(x.Id, x.ClienteId, x.Cliente == null ? "" : x.Cliente.Nombre, x.Tipo, x.Marca, x.Modelo, x.Serie)).ToListAsync());
        equipos.MapPost("", async (EquipoSolicitud dato, TallerContext db) =>
        {
            if (!EquipoValido(dato) || !await db.Clientes.AnyAsync(x => x.Id == dato.ClienteId))
                return Results.BadRequest(new { mensaje = "Selecciona cliente y completa tipo, marca y modelo (hasta 100 caracteres)." });
            var equipo = new Equipo(); Copiar(dato, equipo); db.Equipos.Add(equipo);
            await db.SaveChangesAsync(); return Results.Created($"/api/equipos/{equipo.Id}", new { equipo.Id });
        });
        equipos.MapPut("/{id:int}", async (int id, EquipoSolicitud dato, TallerContext db) =>
        {
            if (!EquipoValido(dato) || !await db.Clientes.AnyAsync(x => x.Id == dato.ClienteId)) return Results.BadRequest(new { mensaje = "Revisa los datos del equipo." });
            var equipo = await db.Equipos.FindAsync(id);
            if (equipo is null) return Results.NotFound();
            if (equipo.ClienteId != dato.ClienteId && await db.Ordenes.AnyAsync(x => x.EquipoId == id))
                return Results.Conflict(new { mensaje = "No se puede cambiar el propietario de un equipo con órdenes." });
            Copiar(dato, equipo); await db.SaveChangesAsync(); return Results.Ok(new { equipo.Id });
        });
        equipos.MapDelete("/{id:int}", async (int id, TallerContext db) =>
        {
            var equipo = await db.Equipos.FindAsync(id);
            if (equipo is null) return Results.NotFound();
            if (await db.Ordenes.AnyAsync(x => x.EquipoId == id)) return Results.Conflict(new { mensaje = "El equipo tiene órdenes registradas." });
            db.Equipos.Remove(equipo); await db.SaveChangesAsync(); return Results.NoContent();
        });
    }
    private static bool ClienteValido(ClienteSolicitud x) => ReglasOrden.TextoValido(x.Nombre, 3, 100)
        && ReglasOrden.TextoValido(x.Telefono, 10, 15) && x.Telefono.Trim().All(char.IsAsciiDigit);
    private static bool EquipoValido(EquipoSolicitud x) => ReglasOrden.TextoValido(x.Tipo, 2, 100)
        && ReglasOrden.TextoValido(x.Marca, 2, 100) && ReglasOrden.TextoValido(x.Modelo, 1, 100) && (x.Serie?.Length ?? 0) <= 100;
    private static void Copiar(EquipoSolicitud x, Equipo e)
    { e.ClienteId = x.ClienteId; e.Tipo = x.Tipo.Trim(); e.Marca = x.Marca.Trim(); e.Modelo = x.Modelo.Trim(); e.Serie = x.Serie?.Trim() ?? ""; }
}
