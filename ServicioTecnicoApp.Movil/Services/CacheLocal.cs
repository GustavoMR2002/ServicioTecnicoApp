using SQLite;
using System.Text.Json;
using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Movil.Services;
public class CopiaOrdenes
{
    [PrimaryKey] public string Clave { get; set; } = "";
    public string Json { get; set; } = "";
    public DateTime ActualizadaEn { get; set; }
}
public class CacheLocal
{
    private readonly SQLiteAsyncConnection db = new(Path.Combine(FileSystem.AppDataDirectory, "servicio_tecnico.db3"));
    private readonly SemaphoreSlim candado = new(1, 1);
    public async Task GuardarAsync(string clave, List<OrdenDto> ordenes)
    {
        await candado.WaitAsync();
        try { await db.CreateTableAsync<CopiaOrdenes>(); await db.InsertOrReplaceAsync(new CopiaOrdenes { Clave = clave, Json = JsonSerializer.Serialize(ordenes), ActualizadaEn = DateTime.UtcNow }); }
        finally { candado.Release(); }
    }
    public async Task<CopiaOrdenes?> LeerAsync(string clave)
    {
        await candado.WaitAsync();
        try { await db.CreateTableAsync<CopiaOrdenes>(); return await db.FindAsync<CopiaOrdenes>(clave); }
        finally { candado.Release(); }
    }
    public async Task BorrarAsync()
    {
        await candado.WaitAsync();
        try { await db.CreateTableAsync<CopiaOrdenes>(); await db.DeleteAllAsync<CopiaOrdenes>(); }
        finally { candado.Release(); }
    }
    public static List<OrdenDto> Ordenes(CopiaOrdenes copia) => JsonSerializer.Deserialize<List<OrdenDto>>(copia.Json) ?? [];
}
