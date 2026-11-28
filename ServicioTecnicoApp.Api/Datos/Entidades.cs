using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Api.Datos;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Cuenta { get; set; } = "";
    public string ClaveHash { get; set; } = "";
    public string Rol { get; set; } = "Tecnico";
    public bool Activo { get; set; } = true;
}
public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
}
public class Equipo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public string Tipo { get; set; } = "";
    public string Marca { get; set; } = "";
    public string Modelo { get; set; } = "";
    public string Serie { get; set; } = "";
}
public class Orden
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public int TecnicoId { get; set; }
    public Usuario? Tecnico { get; set; }
    public string Falla { get; set; } = "";
    public string Diagnostico { get; set; } = "";
    public string Solucion { get; set; } = "";
    public string MotivoCancelacion { get; set; } = "";
    public EstadoOrden Estado { get; set; }
    public DateTime CreadaEn { get; set; }
    public DateTime ModificadaEn { get; set; }
    public int Version { get; set; } = 1;
}
