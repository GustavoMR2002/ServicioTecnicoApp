using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using ServicioTecnicoApp.Api.Datos;
using ServicioTecnicoApp.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
var conexion = builder.Configuration.GetConnectionString("Taller")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:Taller fuera del repositorio.");
var clave = builder.Configuration["Jwt:Clave"] ?? "";
if (Encoding.UTF8.GetByteCount(clave) < 32)
    throw new InvalidOperationException("Jwt:Clave necesita al menos 32 bytes.");
builder.Services.AddDbContext<TallerContext>(o => o.UseNpgsql(conexion));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
        ValidIssuer = "ServicioTecnicoApp", ValidAudience = "ServicioTecnicoApp.Movil",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave)),
        RoleClaimType = "rol", NameClaimType = "nombre", ClockSkew = TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization(o => o.AddPolicy("Administrador", p => p.RequireRole("Administrador")));
builder.Services.AddRateLimiter(o => o.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
    context.Connection.RemoteIpAddress?.ToString() ?? "local",
    _ => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 })));
var app = builder.Build();
app.Use(async (context, next) =>
{
    try { await next(context); }
    catch (DbUpdateConcurrencyException)
    { context.Response.StatusCode = 409; await context.Response.WriteAsJsonAsync(new { mensaje = "La orden cambió. Actualiza antes de guardar." }); }
    catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23503" or "23505" })
    { context.Response.StatusCode = 409; await context.Response.WriteAsJsonAsync(new { mensaje = "Hay datos relacionados o duplicados. Actualiza e inténtalo de nuevo." }); }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Error al procesar la petición");
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { mensaje = "El servidor no pudo completar la operación." });
    }
});
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/api/salud", () => Results.Ok(new { estado = "ok", hora = DateTime.UtcNow }));
app.MapAutenticacion(clave);
app.MapCatalogos();
app.MapOrdenes();
if (builder.Configuration.GetValue<bool>("InicializarBase"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<TallerContext>();
    await db.Database.MigrateAsync();
    await Semilla.CrearAsync(db, builder.Configuration);
}
app.Run();
