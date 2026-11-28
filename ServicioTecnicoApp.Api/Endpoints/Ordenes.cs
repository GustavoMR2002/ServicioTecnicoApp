using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ServicioTecnicoApp.Api.Datos;
using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Api.Endpoints;

public static class Ordenes
{
    private static IQueryable<Orden> Visibles(TallerContext db, ClaimsPrincipal user)
    {
        var lista = db.Ordenes.Include("Equipo.Cliente").Include(x => x.Tecnico).AsQueryable();
        return user.IsInRole("Administrador") ? lista : lista.Where(x => x.TecnicoId == user.UsuarioId());
    }
    private static OrdenDto Dto(Orden x) => new(x.Id, x.EquipoId,
        $"{x.Equipo?.Tipo} {x.Equipo?.Marca} {x.Equipo?.Modelo}", x.Equipo?.Cliente?.Nombre ?? "",
        x.TecnicoId, x.Tecnico?.Nombre ?? "", x.Falla, x.Diagnostico, x.Solucion, x.MotivoCancelacion,
        x.Estado, x.CreadaEn, x.ModificadaEn, x.Version);
    public static void MapOrdenes(this WebApplication app)
    {
        var grupo = app.MapGroup("/api/ordenes").RequireAuthorization();
        grupo.MapGet("", async (TallerContext db, ClaimsPrincipal user) =>
            (await Visibles(db, user).AsNoTracking().OrderByDescending(x => x.ModificadaEn).ToListAsync()).Select(Dto));
        grupo.MapGet("/{id:int}", async (int id, TallerContext db, ClaimsPrincipal user) =>
        {
            var orden = await Visibles(db, user).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return orden is null ? Results.NotFound() : Results.Ok(Dto(orden));
        });
        grupo.MapPost("", async (OrdenSolicitud dato, TallerContext db, ClaimsPrincipal user) =>
        {
            if (!await DatosValidos(dato, db)) return Results.BadRequest(new { mensaje = "Selecciona equipo, técnico y una falla de 10 a 1000 caracteres." });
            var orden = new Orden { EquipoId = dato.EquipoId, TecnicoId = dato.TecnicoId, Falla = dato.Falla.Trim(),
                Estado = EstadoOrden.Pendiente, CreadaEn = DateTime.UtcNow, ModificadaEn = DateTime.UtcNow };
            db.Ordenes.Add(orden); await db.SaveChangesAsync();
            var guardada = await Visibles(db, user).SingleAsync(x => x.Id == orden.Id);
            return Results.Created($"/api/ordenes/{orden.Id}", Dto(guardada));
        }).RequireAuthorization("Administrador");
        grupo.MapPut("/{id:int}", async (int id, OrdenSolicitud dato, TallerContext db, ClaimsPrincipal user) =>
        {
            var orden = await Visibles(db, user).FirstOrDefaultAsync(x => x.Id == id);
            if (orden is null) return Results.NotFound();
            if (orden.Estado != EstadoOrden.Pendiente) return Results.Conflict(new { mensaje = "Solo se editan los datos iniciales de órdenes pendientes." });
            if (orden.Version != dato.Version) return Results.Conflict(new { mensaje = "La orden cambió. Actualiza antes de guardar." });
            if (!await DatosValidos(dato, db)) return Results.BadRequest(new { mensaje = "Revisa equipo, técnico y falla (mínimo 10 caracteres)." });
            orden.EquipoId = dato.EquipoId; orden.TecnicoId = dato.TecnicoId; orden.Falla = dato.Falla.Trim();
            orden.ModificadaEn = DateTime.UtcNow; orden.Version++;
            await db.SaveChangesAsync(); db.ChangeTracker.Clear();
            return Results.Ok(Dto(await Visibles(db, user).SingleAsync(x => x.Id == id)));
        }).RequireAuthorization("Administrador");
        grupo.MapPut("/{id:int}/avance", async (int id, AvanceSolicitud dato, TallerContext db, ClaimsPrincipal user) =>
        {
            var orden = await Visibles(db, user).FirstOrDefaultAsync(x => x.Id == id);
            if (orden is null) return Results.NotFound();
            if (dato.Estado == EstadoOrden.Cancelada && !user.IsInRole("Administrador")) return Results.Forbid();
            if (orden.Version != dato.Version) return Results.Conflict(new { mensaje = "La orden cambió. Actualiza antes de guardar." });
            var error = ReglasOrden.ValidarAvance(orden.Estado, dato, user.IsInRole("Administrador"));
            if (error is not null) return Results.Conflict(new { mensaje = error });
            orden.Estado = dato.Estado; orden.Diagnostico = dato.Diagnostico?.Trim() ?? "";
            orden.Solucion = dato.Solucion?.Trim() ?? "";
            orden.MotivoCancelacion = dato.Estado == EstadoOrden.Cancelada ? dato.MotivoCancelacion.Trim() : "";
            orden.ModificadaEn = DateTime.UtcNow; orden.Version++;
            await db.SaveChangesAsync(); return Results.Ok(Dto(orden));
        });
        grupo.MapDelete("/{id:int}", async (int id, int version, TallerContext db) =>
        {
            var orden = await db.Ordenes.FindAsync(id);
            if (orden is null) return Results.NotFound();
            if (orden.Estado != EstadoOrden.Pendiente || orden.Version != version)
                return Results.Conflict(new { mensaje = "Solo se elimina una orden pendiente sin cambios recientes." });
            db.Ordenes.Remove(orden); await db.SaveChangesAsync(); return Results.NoContent();
        }).RequireAuthorization("Administrador");
    }
    private static async Task<bool> DatosValidos(OrdenSolicitud x, TallerContext db)
        => ReglasOrden.TextoValido(x.Falla, 10) && await db.Equipos.AnyAsync(e => e.Id == x.EquipoId)
        && await db.Usuarios.AnyAsync(u => u.Id == x.TecnicoId && u.Activo && u.Rol == "Tecnico");
}
