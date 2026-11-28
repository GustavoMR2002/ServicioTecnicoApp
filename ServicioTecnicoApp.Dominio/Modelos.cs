namespace ServicioTecnicoApp.Dominio;

public enum EstadoOrden { Pendiente, EnReparacion, Finalizada, Cancelada }
public record UsuarioDto(int Id, string Nombre, string Rol);
public record LoginSolicitud(string Usuario, string Clave);
public record LoginRespuesta(string Token, DateTime ExpiraEn, UsuarioDto Usuario);
public record ClienteDto(int Id, string Nombre, string Telefono);
public record ClienteSolicitud(string Nombre, string Telefono);
public record EquipoDto(int Id, int ClienteId, string Cliente, string Tipo, string Marca, string Modelo, string Serie)
{
    public string Descripcion => $"{Tipo} {Marca} {Modelo} · {Cliente}";
}
public record EquipoSolicitud(int ClienteId, string Tipo, string Marca, string Modelo, string Serie);
public record OrdenDto(int Id, int EquipoId, string Equipo, string Cliente, int TecnicoId,
    string Tecnico, string Falla, string Diagnostico, string Solucion, string MotivoCancelacion,
    EstadoOrden Estado, DateTime CreadaEn, DateTime ModificadaEn, int Version)
{
    public string Titulo => $"Orden #{Id} · {Equipo}";
    public string EstadoTexto => ReglasOrden.Nombre(Estado);
    public string FechaTexto => ModificadaEn.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
}
public record OrdenSolicitud(int EquipoId, int TecnicoId, string Falla, int Version = 0);
public record AvanceSolicitud(EstadoOrden Estado, string Diagnostico, string Solucion,
    string MotivoCancelacion, int Version);
