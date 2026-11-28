using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServicioTecnicoApp.Api.Datos;
using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Api.Endpoints;

public static class Autenticacion
{
    public static int UsuarioId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirstValue("usuario_id"), out var id) ? id : 0;

    public static void MapAutenticacion(this WebApplication app, string clave)
    {
        app.MapPost("/api/auth/login", async (LoginSolicitud login, TallerContext db) =>
        {
            if (string.IsNullOrWhiteSpace(login.Usuario) || string.IsNullOrEmpty(login.Clave) || login.Clave.Length > 72)
                return Results.Unauthorized();
            var cuenta = login.Usuario.Trim().ToLowerInvariant();
            var usuario = await db.Usuarios.SingleOrDefaultAsync(x => x.Cuenta == cuenta && x.Activo);
            if (usuario is null || !BCrypt.Net.BCrypt.Verify(login.Clave, usuario.ClaveHash)) return Results.Unauthorized();
            var expira = DateTime.UtcNow.AddHours(2);
            Claim[] claims = [new("usuario_id", usuario.Id.ToString()), new("nombre", usuario.Nombre), new("rol", usuario.Rol)];
            var token = new JwtSecurityToken("ServicioTecnicoApp", "ServicioTecnicoApp.Movil", claims,
                expires: expira, signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)), SecurityAlgorithms.HmacSha256));
            return Results.Ok(new LoginRespuesta(new JwtSecurityTokenHandler().WriteToken(token), expira,
                new UsuarioDto(usuario.Id, usuario.Nombre, usuario.Rol)));
        }).RequireRateLimiting("login");
        app.MapGet("/api/usuarios/tecnicos", async (TallerContext db) =>
            await db.Usuarios.Where(x => x.Activo && x.Rol == "Tecnico")
                .OrderBy(x => x.Nombre).Select(x => new UsuarioDto(x.Id, x.Nombre, x.Rol)).ToListAsync())
            .RequireAuthorization("Administrador");
    }
}
